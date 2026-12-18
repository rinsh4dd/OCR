using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Models;

public record ParsedDocument(
    DocumentType DocumentType,
    IReadOnlyDictionary<string, string> Fields,
    MrzValidation? MrzValidation = null);
