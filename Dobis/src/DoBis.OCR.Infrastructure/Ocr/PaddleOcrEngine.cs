using System.Diagnostics;
using System.Reflection;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;
using DoBis.OCR.Infrastructure.Helpers;
using DoBis.OCR.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Sdcb.PaddleInference;
using Sdcb.PaddleOCR;
using Sdcb.PaddleOCR.Models;
using Sdcb.PaddleOCR.Models.Local;

namespace DoBis.OCR.Infrastructure.Ocr;

// Registered as a singleton: the Paddle models load once and stay in memory.
public sealed class PaddleOcrEngine : IOcrEngine, IDisposable
{
    private readonly QueuedPaddleOcrAll _ocr;

    public OcrEngineType EngineType => OcrEngineType.PaddleOcr;

    public PaddleOcrEngine(IOptions<PaddleOcrOptions> options)
    {
        var settings = options.Value;
        var model = ResolveModel(settings.Model);

        _ocr = new QueuedPaddleOcrAll(
            () => new PaddleOcrAll(model, PaddleDevice.Mkldnn())
            {
                AllowRotateDetection = settings.AllowRotateDetection,
                Enable180Classification = settings.Enable180Classification,
            },
            consumerCount: Math.Max(1, settings.ConsumerCount),
            boundedCapacity: 64);
    }

    public async Task<OcrResult> RecognizeAsync(byte[] imageBytes, CancellationToken ct = default)
    {
        using var image = ImageHelper.Decode(imageBytes);

        var stopwatch = Stopwatch.StartNew();
        var result = await _ocr.Run(image, cancellationToken: ct);
        // QueuedPaddleOcrAll completes the task on its own worker thread, so this method (and whoever awaits it)
        // carries on running on that thread. At startup the caller is Program.Main, which would then run
        // app.Run() on it and block PaddleOCR's only worker forever: every later image request would hang.
        // Task.Yield moves the rest onto a thread-pool thread and frees the worker for the next image.
        await Task.Yield();
        stopwatch.Stop();

        // Regions with no recognised characters get a NaN score; skip them.
        var blocks = result.Regions
            .Where(r => !string.IsNullOrWhiteSpace(r.Text))
            .Select(r =>
            {
                var rect = r.Rect.BoundingRect();
                var score = float.IsFinite(r.Score) ? MathF.Round(r.Score, 4) : 0f;
                return new OcrTextBlock(r.Text.Trim(), score, new BoundingBox(rect.X, rect.Y, rect.Width, rect.Height));
            })
            .ToList();

        var text = string.Join('\n', blocks.Select(b => b.Text));
        return new OcrResult(text, blocks, stopwatch.ElapsedMilliseconds);
    }

    private static FullOcrModel ResolveModel(string name)
    {
        var property = typeof(LocalFullModels).GetProperty(
            name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);

        if (property?.GetValue(null) is FullOcrModel model)
            return model;

        var available = typeof(LocalFullModels)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(p => p.PropertyType == typeof(FullOcrModel))
            .Select(p => p.Name);

        throw new InvalidOperationException(
            $"Unknown PaddleOcr:Model '{name}'. Available: {string.Join(", ", available)}");
    }

    public void Dispose() => _ocr.Dispose();
}
