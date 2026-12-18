namespace DoBis.OCR.Domain.Models;

public record OcrResult(
    string Text,
    IReadOnlyList<OcrTextBlock> Blocks,
    long ElapsedMilliseconds);
