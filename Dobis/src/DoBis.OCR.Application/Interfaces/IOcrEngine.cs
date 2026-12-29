using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Interfaces;

// Implemented in Infrastructure (PaddleOCR). Application never references an OCR library directly.
public interface IOcrEngine
{
    OcrEngineType EngineType { get; }

    Task<OcrResult> RecognizeAsync(byte[] imageBytes, CancellationToken ct = default);
}
