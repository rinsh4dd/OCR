namespace DoBis.OCR.Application.Models;

/// <summary>Everything found on the page, before the document type is known.</summary>
/// <param name="Rows">Text rows in reading order.</param>
/// <param name="Occurrences">All values found for catalog keys.</param>
/// <param name="AdditionalFields">"Label: Value" pairs whose label is not in the catalog.</param>
public record ExtractionDraft(
    IReadOnlyList<string> Rows,
    IReadOnlyList<FieldOccurrence> Occurrences,
    IReadOnlyDictionary<string, string> AdditionalFields);
