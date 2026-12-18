namespace DoBis.OCR.Domain.Models;

/// <summary>Result of checking the MRZ check digits. If IsValid is true the MRZ was read correctly.</summary>
public record MrzValidation(
    string Format,
    IReadOnlyList<string> MrzLines,
    bool IsValid,
    IReadOnlyList<string> FailedChecks);
