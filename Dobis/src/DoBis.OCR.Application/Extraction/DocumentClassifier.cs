using System.Text.RegularExpressions;
using DoBis.OCR.Application.Catalog;
using DoBis.OCR.Application.Models;
using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.Application.Extraction;

/// <summary>
/// Picks the document type with the highest score:
/// keyword weights found in the text + 1 for each expected key that was found (max 4), +1 more for the type's own number key.
/// Below MinScore the document is Generic.
/// </summary>
public sealed class DocumentClassifier
{
    public const int MinScore = 4;

    private readonly IReadOnlyList<(DocumentTypeDefinition Type, IReadOnlyList<(Regex Pattern, int Weight)> Keywords)> _types =
        DocumentTypeCatalog.All
            .Select(t => (t, (IReadOnlyList<(Regex, int)>)t.Keywords
                .Select(k => (new Regex($@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(k.Phrase)}(?![\p{{L}}\p{{N}}])",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant), k.Weight))
                .ToList()))
            .ToList();

    public DocumentType Classify(ExtractionDraft draft)
    {
        var text = string.Join('\n', draft.Rows);
        var foundKeys = draft.Occurrences.Select(o => o.Key).ToHashSet();

        var best = DocumentType.Generic;
        var bestScore = MinScore - 1;

        foreach (var (type, keywords) in _types)
        {
            // The first expected key is the type's own number (invoiceNumber, receiptNumber, ...): it counts double.
            var keyBonus = Math.Min(4, type.ExpectedKeys.Count(foundKeys.Contains))
                           + (type.ExpectedKeys.Count > 0 && foundKeys.Contains(type.ExpectedKeys[0]) ? 1 : 0);

            var score = keywords.Where(k => k.Pattern.IsMatch(text)).Sum(k => k.Weight) + keyBonus;

            if (score > bestScore)
            {
                best = type.Type;
                bestScore = score;
            }
        }

        return best;
    }
}
