using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Helpers;

/// <summary>
/// OCR engines often return a label and its value as separate blocks ("Invoice No:" | "INV-1").
/// This joins blocks on the same visual row, left to right, so label and value end up on one line.
/// </summary>
public static class TextRowBuilder
{
    public const string ColumnGap = "   ";

    public static IReadOnlyList<string> Build(OcrResult ocr)
    {
        var blocks = ocr.Blocks.Where(b => !string.IsNullOrWhiteSpace(b.Text)).ToList();

        // No positions available: fall back to the plain text lines.
        if (blocks.Count == 0 || blocks.All(b => b.Box.Height == 0))
            return ocr.Text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();

        var rows = new List<List<OcrTextBlock>>();
        foreach (var block in blocks.OrderBy(b => CenterY(b)))
        {
            var row = rows.LastOrDefault();
            if (row is not null && SameRow(row, block))
                row.Add(block);
            else
                rows.Add([block]);
        }

        return rows
            .Select(r => string.Join(ColumnGap, r.OrderBy(b => b.Box.X).Select(b => b.Text.Trim())))
            .ToList();
    }

    private static double CenterY(OcrTextBlock b) => b.Box.Y + b.Box.Height / 2.0;

    // Same row if the block's centre is within half a line height of the row's average centre.
    private static bool SameRow(List<OcrTextBlock> row, OcrTextBlock block)
    {
        var rowCenter = row.Average(CenterY);
        var height = Math.Min(row.Average(b => b.Box.Height), block.Box.Height);
        return Math.Abs(CenterY(block) - rowCenter) <= Math.Max(4, height * 0.5);
    }
}
