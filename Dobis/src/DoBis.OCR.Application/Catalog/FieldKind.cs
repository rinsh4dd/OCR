namespace DoBis.OCR.Application.Catalog;

/// <summary>How a field's value is read and normalised.</summary>
public enum FieldKind
{
    /// <summary>Free text, trimmed.</summary>
    Text,

    /// <summary>Number or code such as an invoice number or licence number.</summary>
    Identifier,

    /// <summary>Normalised to yyyy-MM-dd. Day-first (UAE) when ambiguous.</summary>
    Date,

    /// <summary>Normalised to a plain number with 2 decimals, e.g. 1250.00.</summary>
    Amount,

    /// <summary>Normalised to a plain number, e.g. 5 for 5%.</summary>
    Percent,

    /// <summary>Set by the API itself (e.g. isExpired), never read from a label.</summary>
    Computed
}
