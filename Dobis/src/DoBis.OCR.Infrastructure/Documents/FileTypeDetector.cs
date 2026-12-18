using System.IO.Compression;
using System.Text;

namespace DoBis.OCR.Infrastructure.Documents;

public enum FileKind
{
    Unknown,
    Pdf,
    Image,          // read directly by OpenCV: jpg, png, bmp, webp
    ConvertImage,   // converted with ImageMagick first: heic/heif/avif, tiff (multi-page), gif
    Word,
    Excel,
    Text,
    LegacyOffice    // .doc / .xls (binary): not supported
}

/// <summary>Detects the file type from its first bytes (not the extension, which is often wrong on shared files).</summary>
public static class FileTypeDetector
{
    public static FileKind Detect(byte[] b, string fileName)
    {
        if (StartsWith(b, "%PDF")) return FileKind.Pdf;
        if (b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return FileKind.Image;             // JPEG
        if (b.Length > 8 && b[0] == 0x89 && StartsWith(b, "PNG", 1)) return FileKind.Image;                   // PNG
        if (StartsWith(b, "BM")) return FileKind.Image;                                                       // BMP
        if (StartsWith(b, "RIFF") && StartsWith(b, "WEBP", 8)) return FileKind.Image;                         // WEBP
        if (StartsWith(b, "II*\0") || StartsWith(b, "MM\0*")) return FileKind.ConvertImage;                   // TIFF
        if (StartsWith(b, "GIF8")) return FileKind.ConvertImage;                                              // GIF
        if (StartsWith(b, "ftyp", 4)) return FileKind.ConvertImage;                                           // HEIC / HEIF / AVIF
        if (b.Length > 4 && b[0] == 0xD0 && b[1] == 0xCF && b[2] == 0x11 && b[3] == 0xE0) return FileKind.LegacyOffice;
        if (b.Length > 4 && b[0] == 0x50 && b[1] == 0x4B && b[2] == 0x03 && b[3] == 0x04) return DetectZip(b);
        if (LooksLikeText(b)) return FileKind.Text;
        return FileKind.Unknown;
    }

    private static FileKind DetectZip(byte[] bytes)
    {
        try
        {
            using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
            if (zip.GetEntry("word/document.xml") is not null) return FileKind.Word;
            if (zip.GetEntry("xl/workbook.xml") is not null) return FileKind.Excel;
        }
        catch (InvalidDataException) { }
        return FileKind.Unknown;
    }

    /// <summary>No NUL bytes and valid UTF-8 in the first 8 KB.</summary>
    private static bool LooksLikeText(byte[] b)
    {
        var sample = b.AsSpan(0, Math.Min(b.Length, 8192));
        if (sample.Contains((byte)0)) return false;
        try
        {
            new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(sample[..TrimIncompleteUtf8(sample)]);
            return true;
        }
        catch (DecoderFallbackException) { return false; }
    }

    // Don't fail on a multi-byte character cut at the end of the sample.
    private static int TrimIncompleteUtf8(ReadOnlySpan<byte> s)
    {
        var end = s.Length;
        for (var i = 1; i <= 3 && end - i >= 0; i++)
            if ((s[end - i] & 0xC0) == 0xC0) return end - i;
        return end;
    }

    private static bool StartsWith(byte[] b, string ascii, int offset = 0)
    {
        if (b.Length < offset + ascii.Length) return false;
        for (var i = 0; i < ascii.Length; i++)
            if (b[offset + i] != ascii[i]) return false;
        return true;
    }
}
