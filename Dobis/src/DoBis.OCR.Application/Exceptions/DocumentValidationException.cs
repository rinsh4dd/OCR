namespace DoBis.OCR.Application.Exceptions;

/// <summary>
/// The uploaded file can't be processed (wrong type, empty, too large, not an image).
/// The API returns 400 with this message. Any other exception is a 500.
/// </summary>
public class DocumentValidationException(string message) : Exception(message);
