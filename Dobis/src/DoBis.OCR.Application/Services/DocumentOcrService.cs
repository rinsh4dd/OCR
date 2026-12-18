using System.Globalization;
using DoBis.OCR.Application.Catalog;
using DoBis.OCR.Application.Exceptions;
using DoBis.OCR.Application.Extraction;
using DoBis.OCR.Application.Helpers;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Application.Parsers;
using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Services;

/// <summary>
/// Pipeline: validate file -> OCR -> MRZ (passport / ID) -> extract fields -> classify -> resolve -> checks.
/// </summary>
public class DocumentOcrService(
    IEnumerable<IOcrEngine> engines,
    IDocumentReader documentReader,
    MrzParser mrzParser,
    FieldExtractor fieldExtractor,
    DocumentClassifier classifier,
    FieldResolver resolver) : IDocumentOcrService
{
    public const long MaxFileSizeBytes = 20 * 1024 * 1024; // 20 MB
    public const int MaxPages = 20;

    private readonly IReadOnlyDictionary<OcrEngineType, IOcrEngine> _engines = engines.ToDictionary(e => e.EngineType);

    public async Task<DocumentExtractionResult> ExtractAsync(
        Stream fileStream, string fileName, OcrEngineType engine, CancellationToken ct = default)
    {
        var bytes = await ReadAndValidateAsync(fileStream, ct);

        if (!_engines.TryGetValue(engine, out var ocrEngine))
            throw new InvalidOperationException($"OCR engine '{engine}' is not registered.");

        // Any file -> pages. Pages with an image are OCR'd; pages with text (digital PDF, Word, ...) are used as is.
        var content = documentReader.Read(bytes, fileName, MaxPages);
        var pages = new List<OcrResult>();
        foreach (var page in content.Pages)
        {
            var result = page.Text ?? await ocrEngine.RecognizeAsync(page.Image!, ct);
            pages.Add(result with { Blocks = result.Blocks.Select(b => b with { Page = page.Number }).ToList() });
        }
        var ocr = MergePages(pages);

        // 1. Passport / ID card MRZ: the most reliable source, with check digits.
        var mrz = mrzParser.TryParse(ocr);

        // 2. Labels and patterns on the whole page.
        var draft = fieldExtractor.Extract(ocr);
        var type = mrz?.DocumentType ?? classifier.Classify(draft);
        var fields = resolver.Resolve(draft, type);

        // MRZ values win over values read from the printed labels.
        if (mrz is not null)
            foreach (var (key, value) in mrz.Fields) fields[key] = value;

        AddChecks(fields);

        var expected = DocumentTypeCatalog.ByType.TryGetValue(type, out var definition) ? definition.ExpectedKeys : [];
        var missing = expected.Where(k => !fields.ContainsKey(k)).ToList();

        var confidences = ocr.Blocks.Select(b => b.Confidence).Where(float.IsFinite).ToList();
        var averageConfidence = confidences.Count == 0 ? 0f : MathF.Round(confidences.Average(), 4);

        return new DocumentExtractionResult(
            engine,
            fileName,
            content.Format,
            content.Pages.Count,
            type,
            InCatalogOrder(fields),
            draft.AdditionalFields,
            missing,
            mrz?.MrzValidation,
            averageConfidence,
            ocr.Text,
            ocr.Blocks,
            ocr.ElapsedMilliseconds);
    }

    /// <summary>
    /// Joins pages into one result. Page boxes are shifted down below the previous page,
    /// so rows and "label above value" never mix text from two pages.
    /// </summary>
    private static OcrResult MergePages(List<OcrResult> pages)
    {
        if (pages.Count == 1) return pages[0];

        var blocks = new List<OcrTextBlock>();
        var offset = 0;
        foreach (var page in pages)
        {
            blocks.AddRange(page.Blocks.Select(b => b.Box.Height == 0 ? b : b with { Box = b.Box with { Y = b.Box.Y + offset } }));
            var bottom = page.Blocks.Select(b => b.Box.Y + b.Box.Height).DefaultIfEmpty(0).Max();
            offset += bottom + 1000;
        }

        return new OcrResult(
            string.Join("\n\n", pages.Select(p => p.Text)),
            blocks,
            pages.Sum(p => p.ElapsedMilliseconds));
    }

    private static async Task<byte[]> ReadAndValidateAsync(Stream fileStream, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        await fileStream.CopyToAsync(buffer, ct);

        if (buffer.Length == 0)
            throw new DocumentValidationException("The uploaded file is empty.");
        if (buffer.Length > MaxFileSizeBytes)
            throw new DocumentValidationException($"File is too large. Max size is {MaxFileSizeBytes / 1024 / 1024} MB.");

        return buffer.ToArray();
    }

    /// <summary>isExpired from expiryDate; amountsVerified = subtotal - discount + VAT equals total.</summary>
    private static void AddChecks(Dictionary<string, string> fields)
    {
        if (fields.TryGetValue("expiryDate", out var expiry)
            && DateOnly.TryParseExact(expiry, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            fields["isExpired"] = date < DateOnly.FromDateTime(DateTime.UtcNow) ? "true" : "false";

        var subtotal = ValueNormalizer.ToDecimal(fields.GetValueOrDefault("subtotal"));
        var vat = ValueNormalizer.ToDecimal(fields.GetValueOrDefault("vatAmount"));
        var total = ValueNormalizer.ToDecimal(fields.GetValueOrDefault("totalAmount"));
        var discount = ValueNormalizer.ToDecimal(fields.GetValueOrDefault("discountAmount")) ?? 0;

        if (subtotal is not null && vat is not null && total is not null)
            fields["amountsVerified"] = Math.Abs(subtotal.Value - discount + vat.Value - total.Value) <= 0.05m ? "true" : "false";
    }

    private static Dictionary<string, string> InCatalogOrder(Dictionary<string, string> fields) =>
        fields
            .OrderBy(f => FieldCatalog.Order.GetValueOrDefault(f.Key, int.MaxValue))
            .ToDictionary(f => f.Key, f => f.Value);
}
