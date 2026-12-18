namespace DoBis.OCR.Infrastructure.Options;

public class TesseractOptions
{
    public const string SectionName = "Tesseract";

    // Folder with *.traineddata files. Relative paths are resolved from the app folder.
    public string TessDataPath { get; set; } = "tessdata";

    // Tesseract language code(s), e.g. "eng" or "eng+ara" (each needs its .traineddata file).
    public string Language { get; set; } = "eng";

    // Model used to re-read passport/ID MRZ lines. Falls back to Language if the file is missing.
    public string MrzLanguage { get; set; } = "ocrb";
}
