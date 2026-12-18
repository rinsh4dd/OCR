namespace DoBis.OCR.Infrastructure.Options;

public class PaddleOcrOptions
{
    public const string SectionName = "PaddleOcr";

    // Any LocalFullModels name: EnglishV5, ChineseV5, LatinV5, ArabicV5, KoreanV5, ...
    public string Model { get; set; } = "EnglishV5";

    // Number of OCR engines running in parallel (each uses its own memory).
    public int ConsumerCount { get; set; } = 1;

    // Detect text that is rotated (e.g. vertical text).
    public bool AllowRotateDetection { get; set; } = true;

    // Fix upside-down text (slightly slower).
    public bool Enable180Classification { get; set; } = false;
}
