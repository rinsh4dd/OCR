using DoBis.OCR.Application.Exceptions;
using DoBis.OCR.Application.Models;
using ImageMagick;

namespace DoBis.OCR.Infrastructure.Documents;

/// <summary>
/// Formats OpenCV can't read (HEIC/HEIF/AVIF from phones, GIF, multi-page TIFF) are converted to PNG
/// with ImageMagick, one page per frame. Photos are rotated upright using their EXIF orientation.
/// </summary>
public static class ImageFileReader
{
    public static IReadOnlyList<DocumentPage> ToPages(byte[] bytes, int firstPageNumber, int maxPages)
    {
        if (maxPages <= 0) return [];

        try
        {
            using var frames = new MagickImageCollection(bytes);
            var isGif = frames.Count > 0 && frames[0].Format == MagickFormat.Gif;
            var pages = new List<DocumentPage>();

            foreach (var frame in frames.Take(isGif ? 1 : maxPages)) // GIF: first frame only
            {
                frame.AutoOrient();
                frame.Format = MagickFormat.Png;
                pages.Add(new DocumentPage(firstPageNumber + pages.Count, Image: frame.ToByteArray()));
            }
            return pages;
        }
        catch (MagickException)
        {
            throw new DocumentValidationException("The image could not be read. It may be damaged or in an unsupported format.");
        }
    }
}
