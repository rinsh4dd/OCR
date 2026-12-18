namespace DoBis.OCR.Application.Models;

/// <summary>One value found for a key on a given text row.</summary>
/// <param name="FromLabel">True if found after a label; false if found by its pattern only (e.g. a TRN anywhere).</param>
public record FieldOccurrence(string Key, string Value, int Row, bool FromLabel);
