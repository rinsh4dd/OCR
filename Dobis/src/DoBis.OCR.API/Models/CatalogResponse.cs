using DoBis.OCR.Application.Catalog;
using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.API.Models;

public record CatalogResponse(
    IReadOnlyList<DocumentTypeInfo> DocumentTypes,
    IReadOnlyList<FieldDefinition> Fields);

public record DocumentTypeInfo(
    DocumentType Type,
    string Name,
    string Category,
    IReadOnlyList<string> ExpectedKeys);
