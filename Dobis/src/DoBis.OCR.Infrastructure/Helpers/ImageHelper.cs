using DoBis.OCR.Application.Exceptions;
using OpenCvSharp;

namespace DoBis.OCR.Infrastructure.Helpers;

public static class ImageHelper
{
    /// <summary>Decodes image bytes to a colour Mat. Throws if the bytes are not an image.</summary>
    public static Mat Decode(byte[] imageBytes)
    {
        var image = Cv2.ImDecode(imageBytes, ImreadModes.Color);
        if (image.Empty())
        {
            image.Dispose();
            throw new DocumentValidationException("The file could not be read as an image.");
        }
        return image;
    }

    /// <summary>A small image with text, used to run each engine once at startup so the first real request is fast.</summary>
    public static byte[] CreateWarmUpImage()
    {
        using var image = new Mat(120, 640, MatType.CV_8UC3, Scalar.White);
        Cv2.PutText(image, "DoBis OCR 2026 Total 1,250.00", new Point(20, 75),
            HersheyFonts.HersheySimplex, 1.2, Scalar.Black, 2, LineTypes.AntiAlias);
        return image.ImEncode(".png");
    }

    /// <summary>
    /// Tesseract reads best from grayscale images where text is ~30px high.
    /// Converts to grayscale and upscales small images, returns PNG bytes.
    /// </summary>
    public static byte[] PrepareForTesseract(byte[] imageBytes, int minHeight = 1200)
    {
        using var image = Decode(imageBytes);
        using var gray = new Mat();
        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);

        if (gray.Height < minHeight)
        {
            var scale = Math.Min(3.0, (double)minHeight / gray.Height);
            Cv2.Resize(gray, gray, new Size(), scale, scale, InterpolationFlags.Cubic);
        }

        return gray.ImEncode(".png");
    }
}
