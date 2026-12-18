using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Models;

/// <summary>An uploaded file split into pages, ready for OCR or already holding text.</summary>
/// <param name="Format">Human-readable format, e.g. "PDF (text)", "PDF (scanned)", "Image", "Word".</param>
public record DocumentContent(string Format, IReadOnlyList<DocumentPage> Pages);

/// <summary>One page: either an image to OCR, or text read directly from the file (digital PDF, Word, Excel, text).</summary>
public record DocumentPage(int Number, byte[]? Image = null, OcrResult? Text = null);
