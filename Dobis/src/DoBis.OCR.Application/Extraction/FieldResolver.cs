using DoBis.OCR.Application.Catalog;
using DoBis.OCR.Application.Helpers;
using DoBis.OCR.Application.Models;
using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.Application.Extraction;

/// <summary>
/// Turns all occurrences into one value per key, using the document type:
/// - "trn" on invoices becomes supplierTrn / customerTrn
/// - an unlabelled "date" becomes invoiceDate / transactionDate / issueDate
/// - totalAmount takes the largest total; other keys take the first labelled value, then the first pattern match
/// - invoices and receipts without a supplier label take the supplier name from the top of the page
/// </summary>
public sealed class FieldResolver
{
    private static readonly string[] CustomerWords =
        ["customer", "bill to", "billed to", "buyer", "client", "sold to", "invoice to", "recipient", "ship to", "العميل", "المشتري"];

    public Dictionary<string, string> Resolve(ExtractionDraft draft, DocumentType type)
    {
        var fields = new Dictionary<string, string>();
        var byKey = draft.Occurrences
            .GroupBy(o => o.Key)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(o => o.FromLabel).ThenBy(o => o.Row).ToList());

        foreach (var (key, list) in byKey)
        {
            if (key is "trn" or "date") continue;

            fields[key] = key == "totalAmount"
                ? list.Where(o => o.FromLabel).DefaultIfEmpty(list[0])
                    .MaxBy(o => ValueNormalizer.ToDecimal(o.Value) ?? 0)!.Value
                : list[0].Value;
        }

        ResolveTrn(byKey, type, draft.Rows, fields);
        ResolveDate(byKey, type, fields);

        if (DocumentTypeCatalog.InvoiceLike.Contains(type) && !fields.ContainsKey("supplierName"))
            if (GuessSupplier(draft) is { } supplier) fields["supplierName"] = supplier;

        return fields;
    }

    private static void ResolveTrn(Dictionary<string, List<FieldOccurrence>> byKey, DocumentType type,
        IReadOnlyList<string> rows, Dictionary<string, string> fields)
    {
        if (!byKey.TryGetValue("trn", out var trns)) return;

        var values = trns.OrderBy(o => o.Row).DistinctBy(o => o.Value).ToList();

        if (!DocumentTypeCatalog.InvoiceLike.Contains(type))
        {
            fields["trn"] = values[0].Value;
            return;
        }

        foreach (var trn in values)
        {
            if (fields.ContainsValue(trn.Value)) continue; // already taken by an explicit supplier/customer TRN label

            if (!fields.ContainsKey("customerTrn") && NearCustomer(rows, trn.Row)) fields["customerTrn"] = trn.Value;
            else if (!fields.ContainsKey("supplierTrn")) fields["supplierTrn"] = trn.Value;
            else if (!fields.ContainsKey("customerTrn")) fields["customerTrn"] = trn.Value;
        }
    }

    private static bool NearCustomer(IReadOnlyList<string> rows, int row)
    {
        for (var r = Math.Max(0, row - 3); r <= row; r++)
        {
            var lower = rows[r].ToLowerInvariant();
            if (CustomerWords.Any(lower.Contains)) return true;
        }
        return false;
    }

    private static void ResolveDate(Dictionary<string, List<FieldOccurrence>> byKey, DocumentType type, Dictionary<string, string> fields)
    {
        if (!byKey.TryGetValue("date", out var dates)) return;

        var target = type switch
        {
            DocumentType.Receipt => "transactionDate",
            DocumentType.TaxInvoice or DocumentType.Invoice or DocumentType.UtilityBill => "invoiceDate",
            _ => "issueDate"
        };

        fields.TryAdd(target, dates[0].Value);
    }

    /// <summary>First real text row near the top that isn't a title or a label row.</summary>
    private static string? GuessSupplier(ExtractionDraft draft)
    {
        string[] skip = ["invoice", "receipt", "tax", "quotation", "purchase order", "delivery", "credit note", "فاتورة", "إيصال", "trn", "date"];

        foreach (var row in draft.Rows.Take(5))
        {
            var text = ValueNormalizer.Text(row);
            if (text is null || text.Length < 3) continue;

            var lower = text.ToLowerInvariant();
            if (skip.Any(lower.Contains)
                || row.Contains(':')                      // a "Label: value" row, not a name
                || text.Count(char.IsDigit) >= 3          // address, phone or amount
                || text.Count(char.IsLetter) < text.Length / 2) continue;
            return text;
        }
        return null;
    }
}
