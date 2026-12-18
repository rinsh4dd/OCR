using System.Diagnostics;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;
using DoBis.OCR.Infrastructure.Helpers;
using DoBis.OCR.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Tesseract;

namespace DoBis.OCR.Infrastructure.Ocr;

// Registered as a singleton. TesseractEngine is not thread-safe, so calls are serialised.
public sealed class TesseractOcrEngine : IOcrEngine, IDisposable
{
    private readonly TesseractEngine _engine;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public OcrEngineType EngineType => OcrEngineType.Tesseract;

    public TesseractOcrEngine(IOptions<TesseractOptions> options)
    {
        var settings = options.Value;
        var dataPath = Path.IsPathRooted(settings.TessDataPath)
            ? settings.TessDataPath
            : Path.Combine(AppContext.BaseDirectory, settings.TessDataPath);

        if (!Directory.Exists(dataPath))
            throw new InvalidOperationException($"Tesseract data folder not found: {dataPath}");

        _engine = new TesseractEngine(dataPath, settings.Language, EngineMode.LstmOnly);

        // Second engine for MRZ lines only: an MRZ-trained model (if present) restricted
        // to the MRZ alphabet, so the '<' filler is not misread as K, L or C.
        var mrzLanguage = File.Exists(Path.Combine(dataPath, $"{settings.MrzLanguage}.traineddata"))
            ? settings.MrzLanguage
            : settings.Language;
        _mrzEngine = new TesseractEngine(dataPath, mrzLanguage, EngineMode.LstmOnly);
        _mrzEngine.SetVariable("tessedit_char_whitelist", MrzAlphabet);
    }

    private const string MrzAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789<";
    private readonly TesseractEngine _mrzEngine;

    public async Task<OcrResult> RecognizeAsync(byte[] imageBytes, CancellationToken ct = default)
    {
        var prepared = ImageHelper.PrepareForTesseract(imageBytes);

        await _lock.WaitAsync(ct);
        try
        {
            return await Task.Run(() => Recognize(prepared), ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    private OcrResult Recognize(byte[] png)
    {
        var stopwatch = Stopwatch.StartNew();

        using var pix = Pix.LoadFromMemory(png);
        var blocks = new List<OcrTextBlock>();

        using (var page = _engine.Process(pix))
        using (var iterator = page.GetIterator())
        {
            iterator.Begin();
            do
            {
                var line = iterator.GetText(PageIteratorLevel.TextLine)?.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var confidence = Finite(iterator.GetConfidence(PageIteratorLevel.TextLine) / 100f);
                var box = iterator.TryGetBoundingBox(PageIteratorLevel.TextLine, out var r)
                    ? new BoundingBox(r.X1, r.Y1, r.Width, r.Height)
                    : new BoundingBox(0, 0, 0, 0);

                blocks.Add(new OcrTextBlock(line, confidence, box));
            }
            while (iterator.Next(PageIteratorLevel.TextLine));
        }

        // Re-read MRZ-looking lines with the MRZ-only engine.
        for (var i = 0; i < blocks.Count; i++)
        {
            if (LooksLikeMrz(blocks[i].Text))
                blocks[i] = RereadMrzLine(pix, blocks[i]);
        }

        stopwatch.Stop();
        var text = string.Join('\n', blocks.Select(b => b.Text));
        return new OcrResult(text, blocks, stopwatch.ElapsedMilliseconds);
    }

    private static bool LooksLikeMrz(string line)
    {
        var compact = line.Replace(" ", "");
        return compact.Length >= 20 && compact.Count(c => c == '<') >= 2;
    }

    private OcrTextBlock RereadMrzLine(Pix pix, OcrTextBlock block)
    {
        const int pad = 8;
        var b = block.Box;
        if (b.Width == 0) return block;

        var x1 = Math.Max(0, b.X - pad);
        var y1 = Math.Max(0, b.Y - pad);
        var x2 = Math.Min(pix.Width, b.X + b.Width + pad);
        var y2 = Math.Min(pix.Height, b.Y + b.Height + pad);

        using var page = _mrzEngine.Process(pix, Rect.FromCoords(x1, y1, x2, y2), PageSegMode.SingleLine);
        var text = page.GetText().Replace(" ", "").Trim();
        if (text.Length < 20) return block; // re-read failed, keep the original

        return block with { Text = text, Confidence = Finite(page.GetMeanConfidence()) };
    }

    private static float Finite(float value) => float.IsFinite(value) ? MathF.Round(value, 4) : 0f;

    public void Dispose()
    {
        _engine.Dispose();
        _mrzEngine.Dispose();
        _lock.Dispose();
    }
}
