using System.Globalization;
using System.Text.RegularExpressions;
using DoBis.OCR.Application.Catalog;

namespace DoBis.OCR.Application.Helpers;

/// <summary>
/// Reads a raw value for a field and returns it in a standard format, or null if
/// the text does not hold a valid value of that kind.
/// Dates -> yyyy-MM-dd (day-first, as in the UAE). Amounts -> 1250.00. Percent -> 5.
/// </summary>
public static partial class ValueNormalizer
{
    private static readonly string[] Months =
        ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];

    public static string? Normalize(FieldDefinition field, string raw)
    {
        var value = raw.Trim();
        if (value.Length == 0) return null;

        return field.Key switch
        {
            "trn" or "supplierTrn" or "customerTrn" => Trn(value),
            "emiratesIdNumber" => EmiratesId(value) ?? Identifier(value),
            "iban" => Iban(value),
            "phoneNumber" => Phone(value),
            "email" => EmailRegex().Match(value) is { Success: true } m ? m.Value.ToLowerInvariant() : null,
            "website" => WebsiteRegex().Match(value) is { Success: true } w ? w.Value.ToLowerInvariant() : null,
            "sex" => Sex(value),
            "postalCode" => PostalCodeRegex().Match(value) is { Success: true } pc ? pc.Value.Replace(" ", "") : null,
            "currency" => Currency(value),
            _ => field.Kind switch
            {
                FieldKind.Date => Date(value),
                FieldKind.Amount => Amount(value),
                FieldKind.Percent => Percent(value),
                FieldKind.Identifier => Identifier(value),
                FieldKind.Text => Text(value),
                _ => null
            }
        };
    }

    // ---------- Dates ----------

    public static string? Date(string value)
    {
        var m = IsoDate().Match(value);
        if (m.Success && TryBuild(Int(m, 1), Int(m, 2), Int(m, 3), out var iso)) return iso;

        m = NumericDate().Match(value);
        if (m.Success)
        {
            int a = Int(m, 1), b = Int(m, 2), y = Year(Int(m, 3));
            // Day-first (UAE). If the second part can't be a month, it's month-first.
            if (TryBuild(y, b, a, out iso)) return iso;
            if (TryBuild(y, a, b, out iso)) return iso;
        }

        m = DayMonthNameDate().Match(value);
        if (m.Success && TryBuild(Year(Int(m, 3)), MonthIndex(m.Groups[2].Value), Int(m, 1), out iso)) return iso;

        m = MonthNameDayDate().Match(value);
        if (m.Success && TryBuild(Year(Int(m, 3)), MonthIndex(m.Groups[1].Value), Int(m, 2), out iso)) return iso;

        return null;
    }

    private static int Int(Match m, int group) => int.Parse(m.Groups[group].Value, CultureInfo.InvariantCulture);

    private static int Year(int y) => y switch
    {
        < 100 and <= 50 => 2000 + y,
        < 100 => 1900 + y,
        _ => y
    };

    private static int MonthIndex(string name) =>
        Array.IndexOf(Months, name[..3].ToLowerInvariant()) + 1;

    private static bool TryBuild(int year, int month, int day, out string iso)
    {
        iso = "";
        if (year is < 1900 or > 2100 || month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            return false;
        iso = new DateOnly(year, month, day).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return true;
    }

    // ---------- Amounts ----------

    /// <summary>Picks the money value in the text: prefers numbers with decimals, ignores percentages.</summary>
    public static string? Amount(string value)
    {
        var candidates = AmountRegex().Matches(value)
            .Where(m => !IsPercent(value, m))
            .Select(m => m.Groups[1].Value)
            .ToList();
        if (candidates.Count == 0) return null;

        var pick = candidates.FirstOrDefault(c => c.Contains('.')) ?? candidates[^1];
        return decimal.TryParse(pick.Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out var d)
            ? d.ToString("0.00", CultureInfo.InvariantCulture)
            : null;
    }

    private static bool IsPercent(string text, Match m)
    {
        var after = m.Index + m.Length;
        while (after < text.Length && text[after] == ' ') after++;
        return after < text.Length && text[after] == '%';
    }

    public static decimal? ToDecimal(string? normalizedAmount) =>
        decimal.TryParse(normalizedAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out var d) ? d : null;

    public static string? Percent(string value)
    {
        var m = PercentRegex().Match(value);
        return m.Success ? decimal.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture).ToString("0.##", CultureInfo.InvariantCulture) : null;
    }

    // ---------- Identifiers ----------

    /// <summary>
    /// First code-like token plus following tokens that also look like part of a code
    /// ("A 12345", "AE07 0331 ..."). Must contain a digit.
    /// </summary>
    public static string? Identifier(string value)
    {
        var tokens = MultiSpace().Split(value.Trim()).First().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .SkipWhile(t => !t.Any(char.IsDigit) && (t.StartsWith('(') || t.EndsWith(':') || t.EndsWith(')'))) // "(DEWA): 4567"
            .ToArray();
        if (tokens.Length == 0) return null;

        var parts = new List<string> { tokens[0] };
        foreach (var t in tokens.Skip(1))
        {
            if (t.Any(char.IsDigit) || (t.Length <= 3 && t.All(char.IsUpper))) parts.Add(t);
            else break;
        }

        var id = string.Join(' ', parts).Trim(' ', ':', '.', ',', ';', '|', '-');
        return id.Any(char.IsDigit) ? id : null;
    }

    public static string? Trn(string value)
    {
        var m = TrnRegex().Match(value);
        return m.Success ? Digits(m.Value) : null;
    }

    public static string? EmiratesId(string value)
    {
        var m = EmiratesIdRegex().Match(value);
        if (!m.Success) return null;
        var d = Digits(m.Value);
        return $"{d[..3]}-{d[3..7]}-{d[7..14]}-{d[14]}";
    }

    /// <summary>AE + 21 digits. OCR often reads 0 as O and 1 as I/L inside the digits, so those are fixed.</summary>
    public static string? Iban(string value)
    {
        var m = IbanRegex().Match(value.ToUpperInvariant());
        if (!m.Success) return null;

        var digits = m.Value[2..].Replace(" ", "").Replace('O', '0').Replace('I', '1').Replace('L', '1');
        return "AE" + digits;
    }

    /// <summary>UAE numbers to +971...; other numbers kept as digits with a leading + if present.</summary>
    public static string? Phone(string value)
    {
        var m = PhoneRegex().Match(value);
        if (!m.Success) return null;

        var digits = Digits(m.Value);
        if (digits.StartsWith("00971")) return "+971" + digits[5..];
        if (digits.StartsWith("971")) return "+" + digits;
        if (digits.StartsWith('0') && digits.Length is 9 or 10) return "+971" + digits[1..];
        return digits.Length >= 7 ? (m.Value.TrimStart().StartsWith('+') ? "+" : "") + digits : null;
    }

    private static string? Sex(string value)
    {
        var v = value.Trim().ToUpperInvariant();
        if (v.StartsWith("M") || v.Contains("ذكر")) return "M";
        if (v.StartsWith("F") || v.Contains("أنثى") || v.Contains("انثى")) return "F";
        return null;
    }

    private static string? Currency(string value)
    {
        var m = CurrencyRegex().Match(value);
        if (!m.Success) return null;
        var c = m.Value.ToUpperInvariant();
        return c is "DHS" or "DH" or "د.إ" or "درهم" ? "AED" : c;
    }

    public static string? FindCurrency(string text) => Currency(text);

    // ---------- Text ----------

    /// <summary>Trim punctuation, collapse spaces, drop the Arabic part of a bilingual value.</summary>
    public static string? Text(string value)
    {
        var v = MultiSpace().Split(value.Trim())[0]; // stop at a column gap
        if (v.Any(c => c is >= 'A' and <= 'z')) v = ArabicRegex().Replace(v, "");
        v = OneSpace().Replace(v, " ").Trim(' ', ':', '-', '|', ',', ';', '/', '.');
        if (v.Length == 0) return null;
        return v.Length > 150 ? v[..150] : v;
    }

    public static string Digits(string s) => new(s.Where(char.IsDigit).ToArray());

    // ---------- Patterns ----------

    [GeneratedRegex(@"\b(\d{4})[-/.](\d{1,2})[-/.](\d{1,2})\b")]
    private static partial Regex IsoDate();

    [GeneratedRegex(@"\b(\d{1,2})[-/.](\d{1,2})[-/.](\d{4}|\d{2})\b")]
    private static partial Regex NumericDate();

    [GeneratedRegex(@"\b(\d{1,2})(?:st|nd|rd|th)?[\s\-/.]*(jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec)[a-z]*\.?[\s\-/.,]*(\d{4}|\d{2})\b", RegexOptions.IgnoreCase)]
    private static partial Regex DayMonthNameDate();

    [GeneratedRegex(@"\b(jan|feb|mar|apr|may|jun|jul|aug|sep|oct|nov|dec)[a-z]*\.?\s+(\d{1,2})(?:st|nd|rd|th)?,?\s+(\d{4})\b", RegexOptions.IgnoreCase)]
    private static partial Regex MonthNameDayDate();

    [GeneratedRegex(@"(?<![\d.,])(\d{1,3}(?:,\d{3})+(?:\.\d{1,3})?|\d+(?:\.\d{1,3})?)(?!\d)")]
    private static partial Regex AmountRegex();

    [GeneratedRegex(@"(\d{1,2}(?:\.\d+)?)\s*%")]
    private static partial Regex PercentRegex();

    /// <summary>UAE TRN: 15 digits starting with 100, optional separators.</summary>
    [GeneratedRegex(@"(?<!\d)1[\s-]?0[\s-]?0(?:[\s-]?\d){12}(?!\d)")]
    public static partial Regex TrnRegex();

    [GeneratedRegex(@"(?<!\d)784[\s-]?\d{4}[\s-]?\d{7}[\s-]?\d(?!\d)")]
    public static partial Regex EmiratesIdRegex();

    [GeneratedRegex(@"\bAE[\dOIL]{2}(?:\s?[\dOIL]){19}\b")]
    public static partial Regex IbanRegex();

    [GeneratedRegex(@"(?<![\w])(?:\+|00)?[\d][\d\s\-()]{6,16}\d")]
    private static partial Regex PhoneRegex();

    /// <summary>UAE phone numbers only, used when scanning text without labels.</summary>
    [GeneratedRegex(@"(?<![\d+])(?:\+971|00971|0)[\s-]?(?:5[0-9]|[2-9])[\s-]?\d{3}[\s-]?\d{4}(?!\d)")]
    public static partial Regex UaePhoneRegex();

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    public static partial Regex EmailRegex();

    [GeneratedRegex(@"(?:https?://)?(?:www\.)[A-Za-z0-9.-]+\.[A-Za-z]{2,}(?:/\S*)?", RegexOptions.IgnoreCase)]
    public static partial Regex WebsiteRegex();

    [GeneratedRegex(@"\b(?:AED|USD|EUR|GBP|SAR|INR|OMR|QAR|KWD|BHD|DHS|DH)\b|د\.إ|درهم", RegexOptions.IgnoreCase)]
    private static partial Regex CurrencyRegex();

    /// <summary>PIN / postal / ZIP code: 3-10 digits, e.g. "676551" or "676 551".</summary>
    [GeneratedRegex(@"(?<!\d)\d{3}\s?\d{0,7}(?!\d)")]
    private static partial Regex PostalCodeRegex();

    [GeneratedRegex(@"[؀-ۿ]+")]
    private static partial Regex ArabicRegex();

    [GeneratedRegex(@"\s{3,}")]
    private static partial Regex MultiSpace();

    [GeneratedRegex(@"\s+")]
    private static partial Regex OneSpace();
}
