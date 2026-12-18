using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.Application.Catalog;

/// <param name="Type">The document type.</param>
/// <param name="Name">Display name.</param>
/// <param name="Category">"Personal" or "Business".</param>
/// <param name="Keywords">Phrases (lower case) that point to this type, with a weight. Strong title phrases weigh more.</param>
/// <param name="ExpectedKeys">Keys this document normally has. Missing ones are reported in "missingFields".</param>
public record DocumentTypeDefinition(
    DocumentType Type,
    string Name,
    string Category,
    IReadOnlyList<(string Phrase, int Weight)> Keywords,
    IReadOnlyList<string> ExpectedKeys);
