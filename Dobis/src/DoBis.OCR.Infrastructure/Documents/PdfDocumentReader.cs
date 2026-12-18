using DoBis.OCR.Application.Exceptions;
using DoBis.OCR.Application.Models;
using PDFtoImage;
using SkiaSharp;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Exceptions;

namespace DoBis.OCR.Infrastructure.Documents;

/// <summary>
/// PDF pages with real text are read directly (exact, fast). Scanned pages (no text) are
/// rendered to an image at 200 DPI for OCR. Mixed PDFs are handled page by page.
/// </summary>
public static class PdfDocumentReader
{
    private const int RenderDpi = 200;
    private const int MinLettersForTextPage = 20;
    private const double PointsToPixels = RenderDpi / 72.0;

    public static DocumentContent Read(byte[] bytes, int maxPages)
    {
        PdfDocument document;
        try
        {
            document = PdfDocument.Open(bytes);
        }
        catch (PdfDocumentEncryptedException)
        {
            throw new DocumentValidationException("The PDF is password protected. Upload an unprotected copy.");
        }
        catch (Exception)
        {
            return RenderAll(bytes, maxPages); // unusual PDF the text reader can't parse: OCR every page
        }

        using (document)
        {
            var total = document.NumberOfPages;
            var count = Math.Min(total, maxPages);
            var pages = new List<DocumentPage>();
            int textPages = 0, scannedPages = 0;

            for (var n = 1; n <= count; n++)
            {
                var page = document.GetPage(n);
                var words = page.GetWords().ToList();

                if (words.Sum(w => w.Text.Count(char.IsLetter)) >= MinLettersForTextPage)
                {
                    // PDF y runs bottom-up; convert to top-down pixels like an image.
                    var text = TextPageBuilder.FromWords(words.Select(w => (
                        w.Text,
                        w.BoundingBox.Left * PointsToPixels,
                        (page.Height - w.BoundingBox.Top) * PointsToPixels,
                        w.BoundingBox.Width * PointsToPixels,
                        w.BoundingBox.Height * PointsToPixels)));
                    pages.Add(new DocumentPage(n, Text: text));
                    textPages++;
                }
                else
                {
                    pages.Add(new DocumentPage(n, Image: RenderPage(bytes, n - 1)));
                    scannedPages++;
                }
            }

            var kind = (textPages, scannedPages) switch
            {
                (_, 0) => "PDF (text)",
                (0, _) => "PDF (scanned)",
                _ => "PDF (text + scanned)"
            };
            return new DocumentContent(Format(kind, count, total), pages);
        }
    }

    private static DocumentContent RenderAll(byte[] bytes, int maxPages)
    {
        int total;
        try
        {
            total = Conversion.GetPageCount(bytes);
        }
        catch (Exception)
        {
            throw new DocumentValidationException("The PDF could not be read. It may be damaged.");
        }

        var count = Math.Min(total, maxPages);
        var pages = Enumerable.Range(0, count).Select(i => new DocumentPage(i + 1, Image: RenderPage(bytes, i))).ToList();
        return new DocumentContent(Format("PDF (scanned)", count, total), pages);
    }

    private static byte[] RenderPage(byte[] pdf, int pageIndex)
    {
        using var bitmap = Conversion.ToImage(pdf, page: pageIndex, options: new RenderOptions(Dpi: RenderDpi));
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }

    private static string Format(string kind, int read, int total) =>
        read < total ? $"{kind}, first {read} of {total} pages" : kind;
}
