using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using DoBis.OCR.Application.Exceptions;
using DoBis.OCR.Application.Interfaces;
using DoBis.OCR.Application.Models;

namespace DoBis.OCR.Infrastructure.Documents;

/// <summary>Detects the file type and turns the file into pages (images to OCR, or text read directly).</summary>
public sealed partial class DocumentReader : IDocumentReader
{
    public const string SupportedFormats =
        "PDF, JPG, PNG, BMP, WEBP, GIF, TIFF, HEIC/HEIF, AVIF, Word (.docx), Excel (.xlsx), TXT, CSV, HTML, JSON, XML";

    public DocumentContent Read(byte[] content, string fileName, int maxPages) =>
        FileTypeDetector.Detect(content, fileName) switch
        {
            FileKind.Pdf => PdfDocumentReader.Read(content, maxPages),
            FileKind.Image => new DocumentContent("Image", [new DocumentPage(1, Image: content)]),
            FileKind.ConvertImage => Images(content, maxPages),
            FileKind.Word => OfficeDocumentReader.ReadWord(content, maxPages),
            FileKind.Excel => OfficeDocumentReader.ReadExcel(content, maxPages),
            FileKind.Text => new DocumentContent("Text", [new DocumentPage(1, Text: TextPageBuilder.FromLines(TextLines(content, fileName)))]),
            FileKind.LegacyOffice => throw new DocumentValidationException(
                "Old Word/Excel format (.doc/.xls) is not supported. Save it as .docx, .xlsx or PDF and upload again."),
            _ => throw new DocumentValidationException($"Unsupported file type. Supported: {SupportedFormats}.")
        };

    private static DocumentContent Images(byte[] content, int maxPages)
    {
        var pages = ImageFileReader.ToPages(content, 1, maxPages);
        return new DocumentContent(pages.Count > 1 ? "Image (multi-page)" : "Image", pages);
    }

    /// <summary>Plain text; HTML without tags; CSV/TSV cells joined with a column gap.</summary>
    private static IEnumerable<string> TextLines(byte[] content, string fileName)
    {
        var text = Encoding.UTF8.GetString(content).TrimStart('﻿');
        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        if (ext is ".html" or ".htm" || text.TrimStart().StartsWith('<') && text.Contains("<html", StringComparison.OrdinalIgnoreCase))
        {
            text = HtmlBreaks().Replace(text, "\n");
            text = WebUtility.HtmlDecode(HtmlTags().Replace(text, " "));
        }

        var lines = text.Split('\n').Select(l => l.TrimEnd('\r'));
        if (ext is ".csv" or ".tsv")
            lines = lines.Select(l => string.Join(TextPageBuilder.ColumnGap,
                CsvCell().Matches(l).Select(m => m.Groups[1].Success ? m.Groups[1].Value.Replace("\"\"", "\"") : m.Groups[2].Value.Trim())
                    .Where(c => c.Length > 0)));

        return lines;
    }

    [GeneratedRegex(@"<\s*(br|/p|/div|/tr|/li|/h\d)[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlBreaks();

    [GeneratedRegex(@"<script[\s\S]*?</script>|<style[\s\S]*?</style>|<[^>]+>", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlTags();

    // "quoted, value" or plain value, separated by , ; or tab
    [GeneratedRegex("(?:^|[,;\\t])(?:\"((?:[^\"]|\"\")*)\"|([^,;\\t]*))")]
    private static partial Regex CsvCell();
}
