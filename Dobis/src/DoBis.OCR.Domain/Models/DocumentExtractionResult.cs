using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.Domain.Models;

/// <param name="Fields">Standard keys from the key catalog (GET /api/catalog), in catalog order.</param>
/// <param name="AdditionalFields">"Label: Value" pairs whose label is not in the catalog, keyed by the label in camelCase.</param>
/// <param name="MissingFields">Keys this document type normally has that were not found.</param>
public record DocumentExtractionResult(
    OcrEngineType Engine,
    string FileName,
    string FileFormat,
    int PageCount,
    DocumentType DocumentType,
    IReadOnlyDictionary<string, string> Fields,
    IReadOnlyDictionary<string, string> AdditionalFields,
    IReadOnlyList<string> MissingFields,
    MrzValidation? MrzValidation,
    float AverageConfidence,
    string RawText,
    IReadOnlyList<OcrTextBlock> Lines,
    long ElapsedMilliseconds);
