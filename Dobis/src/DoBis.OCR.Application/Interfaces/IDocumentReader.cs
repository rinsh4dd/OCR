using DoBis.OCR.Application.Models;

namespace DoBis.OCR.Application.Interfaces;

/// <summary>Turns any supported file (image, PDF, Word, Excel, text) into pages. Implemented in Infrastructure.</summary>
public interface IDocumentReader
{
    /// <exception cref="Exceptions.DocumentValidationException">Unsupported, corrupt or password-protected file.</exception>
    DocumentContent Read(byte[] content, string fileName, int maxPages);
}
