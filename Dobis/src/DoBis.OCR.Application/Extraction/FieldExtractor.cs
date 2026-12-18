using System.Text;
using System.Text.RegularExpressions;
using DoBis.OCR.Application.Catalog;
using DoBis.OCR.Application.Helpers;
using DoBis.OCR.Application.Models;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Extraction;

/// <summary>
/// Finds catalog fields in OCR text:
/// 1. Label matching: "Invoice No: INV-1", "Total AED 1,050.00", or a label alone with its value on the next row.
/// 2. Pattern scanning: TRN, Emirates ID number, IBAN, UAE phone, email, website, VAT rate and currency anywhere in the text.
/// Labels not in the catalog ("Label: Value") are kept as additional fields.
/// </summary>
public sealed partial class FieldExtractor
{
    private sealed record Label(FieldDefinition Field, Regex Pattern, int WordCount);

    private sealed record LabelMatch(Label Label, int Start, int LabelEnd, int ValueStart, bool HasSeparator);

    private readonly IReadOnlyList<Label> _labels;

    public FieldExtractor()
    {
        var seen = new Dictionary<string, string>();
        var labels = new List<Label>();

        foreach (var field in FieldCatalog.All)
        {
            foreach (var label in field.Labels)
            {
                var normalized = label.Trim().ToLowerInvariant();
                if (seen.TryGetValue(normalized, out var owner))
                    throw new InvalidOperationException($"Label '{label}' is defined for both '{owner}' and '{field.Key}'.");
                seen[normalized] = field.Key;

                labels.Add(new Label(field, BuildPattern(normalized), normalized.Split(' ').Length));
            }
        }

        _labels = labels;
    }

    public ExtractionDraft Extract(OcrResult ocr)
    {
        var rows = TextRowBuilder.Build(ocr);
        var occurrences = new List<FieldOccurrence>();
        var additional = new Dictionary<string, string>();

        for (var i = 0; i < rows.Count; i++)
        {
            var matches = FindLabels(rows[i]);
            if (matches.Count == 0)
            {
                AddAdditionalField(rows[i], additional);
                continue;
            }

            for (var j = 0; j < matches.Count; j++)
            {
                var match = matches[j];
                var end = j + 1 < matches.Count ? matches[j + 1].Start : rows[i].Length;
                var raw = rows[i][match.ValueStart..end];
                var fromNextRow = false;

                // Label with nothing after it ("Bill To:"): the value is usually below it, in the
                // first column of the next row (other columns may hold other fields).
                if (string.IsNullOrWhiteSpace(raw) && match.Start == 0 && i + 1 < rows.Count)
                {
                    var below = rows[i + 1].Split(TextRowBuilder.ColumnGap)[0];

                    // Some engines join columns with a single space: stop at the next label on that row.
                    var nextLabel = FindLabels(below).FirstOrDefault(m => m.Start > 0 && m.HasSeparator);
                    if (nextLabel is not null) below = below[..nextLabel.Start];

                    if (!StartsWithLabel(below))
                    {
                        raw = below;
                        fromNextRow = true;
                    }
                }

                if (!Accept(match, fromNextRow)) continue;

                var value = ValueNormalizer.Normalize(match.Label.Field, raw);
                if (value is not null)
                    occurrences.Add(new FieldOccurrence(match.Label.Field.Key, value, fromNextRow ? i + 1 : i, FromLabel: true));
            }
        }

        ExtractLabelsAboveValues(ocr, rows, occurrences);
        ScanPatterns(rows, occurrences);
        return new ExtractionDraft(rows, occurrences, additional);
    }

    // ---------- Labels ----------

    /// <summary>"invoice no" -> invoice[\s.\-/]*no\.? with word boundaries, then an optional ':' / '-' / '#' separator.</summary>
    private static Regex BuildPattern(string label)
    {
        var body = string.Join(@"[\s.\-/]*", label.Split(' ').Select(Regex.Escape));
        return new Regex(
            $@"(?<![\p{{L}}\p{{N}}]){body}\.?(?![\p{{L}}\p{{N}}])(?<sep>\s*(?:[:：]|-(?=\s)|#|=)?\s*)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private List<LabelMatch> FindLabels(string row) =>
        FindAllLabels(row)
            // A label in the middle of a row counts only with a separator ("Date: ...") or
            // as a multi-word label ("Invoice Date ..."), so words inside a value don't split it.
            .Where(m => m.Start == 0 || m.HasSeparator || m.Label.WordCount >= 2)
            .ToList();

    /// <summary>Every label in the text, keeping the longest one where labels overlap.</summary>
    private List<LabelMatch> FindAllLabels(string text)
    {
        var all = new List<LabelMatch>();
        foreach (var label in _labels)
        {
            foreach (Match m in label.Pattern.Matches(text))
            {
                var sep = m.Groups["sep"];
                // ':' etc., or a column gap ("Designation | Senior Accountant" in a table or form).
                var hasSeparator = sep.Value.IndexOfAny([':', '：', '-', '=']) >= 0
                                   || (sep.Value.Contains(TextRowBuilder.ColumnGap) && m.Index + m.Length < text.Length);
                all.Add(new LabelMatch(label, m.Index, sep.Index, m.Index + m.Length, hasSeparator));
            }
        }

        var chosen = new List<LabelMatch>();
        foreach (var m in all.OrderBy(m => m.Start).ThenByDescending(m => m.LabelEnd - m.Start))
        {
            if (chosen.Count > 0 && m.Start < chosen[^1].LabelEnd) continue;
            chosen.Add(m);
        }
        return chosen;
    }

    // ---------- Labels above values (uses block positions) ----------

    /// <summary>
    /// Forms like passports and ID cards print the label with the value below it, often with a
    /// translation in front ("जन्म तिथि / Date of Birth" over "05/05/2004"). For each block that
    /// is just a label, take the block directly below it.
    /// </summary>
    private void ExtractLabelsAboveValues(OcrResult ocr, IReadOnlyList<string> rows, List<FieldOccurrence> occurrences)
    {
        var blocks = ocr.Blocks.Where(b => b.Box.Height > 0 && !string.IsNullOrWhiteSpace(b.Text)).ToList();

        foreach (var block in blocks)
        {
            var label = LabelOnly(block.Text);
            if (label is null) continue;

            var value = BlockBelow(blocks, block);
            if (value is null || LabelOnly(value.Text) is not null) continue;

            var raw = value.Text;

            // Addresses run over several lines: keep adding the lines below until the next label.
            if (label.Key == "address")
            {
                var current = value;
                for (var n = 0; n < 3 && BlockBelow(blocks, current) is { } next && IsAddressLine(next.Text); n++)
                {
                    raw += ", " + next.Text;
                    current = next;
                }
            }

            var normalized = ValueNormalizer.Normalize(label, raw);
            if (normalized is null || occurrences.Any(o => o.Key == label.Key && o.Value == normalized)) continue;

            var row = rows.ToList().FindIndex(r => r.Contains(value.Text));
            occurrences.Add(new FieldOccurrence(label.Key, normalized, row < 0 ? rows.Count : row, FromLabel: true));
        }
    }

    /// <summary>A line that continues an address: no labels, or only address parts like "PIN:" / "P.O. Box".</summary>
    private bool IsAddressLine(string text) =>
        FindAllLabels(text).All(m => m.Label.Field.Key is "postalCode" or "poBox");

    /// <summary>
    /// The field if the block is only a label: nothing after it, and before it at most a
    /// translation ending in '/' ("Re/ Sex", ". / Passport No.").
    /// </summary>
    private FieldDefinition? LabelOnly(string text)
    {
        var match = FindAllLabels(text).LastOrDefault();
        if (match is null || match.Label.Field.Kind == FieldKind.Computed) return null;

        var before = text[..match.Start].Trim();
        var after = text[match.ValueStart..].Trim(' ', ':', '.', '-', '/', '|');

        return after.Length == 0 && (before.Length == 0 || before.EndsWith('/')) ? match.Label.Field : null;
    }

    /// <summary>Nearest block under the label, horizontally overlapping it, within about two line heights.</summary>
    private static OcrTextBlock? BlockBelow(List<OcrTextBlock> blocks, OcrTextBlock label)
    {
        var a = label.Box;
        var bottom = a.Y + a.Height;

        return blocks
            .Where(b => b != label)
            .Where(b => b.Box.Y >= a.Y + a.Height * 0.5 && b.Box.Y - bottom <= a.Height * 2.2)
            .Where(b => b.Box.X < a.X + a.Width && b.Box.X + b.Box.Width > a.X)
            .OrderBy(b => b.Box.Y)
            .ThenBy(b => Math.Abs(b.Box.X - a.X))
            .FirstOrDefault();
    }

    private bool StartsWithLabel(string row) => FindLabels(row).Any(m => m.Start == 0);

    /// <summary>Text needs a clear label ("Name:", a multi-word label, or the value on the next row). Other kinds validate their own value.</summary>
    private static bool Accept(LabelMatch match, bool fromNextRow) =>
        match.Label.Field.Kind != FieldKind.Text
        || match.HasSeparator
        || fromNextRow
        || (match.Start == 0 && match.Label.WordCount >= 2);

    // ---------- Patterns ----------

    private static void ScanPatterns(IReadOnlyList<string> rows, List<FieldOccurrence> occurrences)
    {
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];

            foreach (Match m in ValueNormalizer.TrnRegex().Matches(row))
                AddPattern(occurrences, "trn", ValueNormalizer.Digits(m.Value), i);

            foreach (Match m in ValueNormalizer.EmiratesIdRegex().Matches(row))
                AddPattern(occurrences, "emiratesIdNumber", ValueNormalizer.EmiratesId(m.Value)!, i);

            if (ValueNormalizer.Iban(row) is { } iban)
                AddPattern(occurrences, "iban", iban, i);

            if (ValueNormalizer.EmailRegex().Match(row) is { Success: true } email)
                AddPattern(occurrences, "email", email.Value.ToLowerInvariant(), i);

            if (ValueNormalizer.WebsiteRegex().Match(row) is { Success: true } web)
                AddPattern(occurrences, "website", web.Value.ToLowerInvariant(), i);

            if (ValueNormalizer.UaePhoneRegex().Match(row) is { Success: true } phone && ValueNormalizer.Phone(phone.Value) is { } p)
                AddPattern(occurrences, "phoneNumber", p, i);

            var lower = row.ToLowerInvariant();
            if ((lower.Contains("vat") || lower.Contains("tax") || lower.Contains("ضريبة")) && ValueNormalizer.Percent(row) is { } rate)
                AddPattern(occurrences, "vatRate", rate, i);
        }

        var currency = ValueNormalizer.FindCurrency(string.Join('\n', rows));
        if (currency is not null) AddPattern(occurrences, "currency", currency, 0);
    }

    private static void AddPattern(List<FieldOccurrence> occurrences, string key, string value, int row)
    {
        if (!occurrences.Any(o => o.Key == key && o.Value == value))
            occurrences.Add(new FieldOccurrence(key, value, row, FromLabel: false));
    }

    // ---------- Additional fields ----------

    private static void AddAdditionalField(string row, Dictionary<string, string> additional)
    {
        var m = GenericKeyValue().Match(row);
        if (!m.Success) return;

        var key = ToCamelCase(m.Groups["key"].Value);
        var value = ValueNormalizer.Text(m.Groups["value"].Value);
        if (key.Length == 0 || value is null || FieldCatalog.ByKey.ContainsKey(key)) return;

        var finalKey = key;
        for (var n = 2; additional.ContainsKey(finalKey); n++) finalKey = $"{key}{n}";
        additional[finalKey] = value;
    }

    private static string ToCamelCase(string label)
    {
        var words = NonAlphaNumeric().Split(label).Where(w => w.Length > 0).ToArray();
        var sb = new StringBuilder();
        for (var i = 0; i < words.Length; i++)
        {
            var w = words[i].ToLowerInvariant();
            sb.Append(i == 0 ? w : char.ToUpperInvariant(w[0]) + w[1..]);
        }
        return sb.ToString();
    }

    [GeneratedRegex(@"^\s*(?<key>[A-Za-z][A-Za-z0-9 .'/()&#-]{1,40}?)\s*[:：]\s*(?<value>\S.*)$")]
    private static partial Regex GenericKeyValue();

    [GeneratedRegex("[^A-Za-z0-9]+")]
    private static partial Regex NonAlphaNumeric();
}
