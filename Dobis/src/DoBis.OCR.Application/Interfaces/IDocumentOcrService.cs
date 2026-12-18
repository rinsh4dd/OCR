using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Interfaces;

public interface IDocumentOcrService
{
    Task<DocumentExtractionResult> ExtractAsync(
        Stream fileStream, string fileName, OcrEngineType engine, CancellationToken ct = default);
}
