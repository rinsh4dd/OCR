namespace DoBis.OCR.Application.Catalog;

/// <param name="Key">Standard key returned in the API's "fields" object.</param>
/// <param name="Group">Category, used for documentation and grouping in the UI.</param>
/// <param name="Kind">How the value is read and normalised.</param>
/// <param name="Description">What the field means.</param>
/// <param name="Labels">Labels (English and Arabic, lower case) that may appear before the value on a document.</param>
public record FieldDefinition(
    string Key,
    string Group,
    FieldKind Kind,
    string Description,
    IReadOnlyList<string> Labels);
