using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Infrastructure.Documents;

/// <summary>Builds an OcrResult from text that was read directly from a file (no OCR, confidence 1).</summary>
public static class TextPageBuilder
{
    public const string ColumnGap = "   ";

    /// <summary>Plain lines without positions (Word, Excel, text files).</summary>
    public static OcrResult FromLines(IEnumerable<string> lines)
    {
        var blocks = lines
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .Select(l => new OcrTextBlock(l, 1f, new BoundingBox(0, 0, 0, 0)))
            .ToList();
        return new OcrResult(string.Join('\n', blocks.Select(b => b.Text)), blocks, 0);
    }

    /// <summary>
    /// Positioned words (digital PDF) -> blocks. Words on the same line are joined with a space;
    /// a wide gap starts a new block (another column), like an OCR engine would return them.
    /// </summary>
    public static OcrResult FromWords(IEnumerable<(string Text, double X, double Y, double Width, double Height)> words)
    {
        var lines = new List<List<(string Text, double X, double Y, double Width, double Height)>>();
        foreach (var w in words.Where(w => !string.IsNullOrWhiteSpace(w.Text)).OrderBy(w => w.Y + w.Height / 2))
        {
            var line = lines.LastOrDefault();
            if (line is not null && Math.Abs(line.Average(x => x.Y + x.Height / 2) - (w.Y + w.Height / 2)) <= w.Height * 0.5)
                line.Add(w);
            else
                lines.Add([w]);
        }

        var blocks = new List<OcrTextBlock>();
        foreach (var line in lines)
        {
            var sorted = line.OrderBy(w => w.X).ToList();
            var segment = new List<(string Text, double X, double Y, double Width, double Height)> { sorted[0] };

            foreach (var w in sorted.Skip(1))
            {
                var prev = segment[^1];
                if (w.X - (prev.X + prev.Width) > Math.Max(prev.Height, w.Height) * 1.5)
                {
                    blocks.Add(ToBlock(segment));
                    segment = [];
                }
                segment.Add(w);
            }
            blocks.Add(ToBlock(segment));
        }

        return new OcrResult(string.Join('\n', blocks.Select(b => b.Text)), blocks, 0);
    }

    private static OcrTextBlock ToBlock(List<(string Text, double X, double Y, double Width, double Height)> words)
    {
        var x = words.Min(w => w.X);
        var y = words.Min(w => w.Y);
        var right = words.Max(w => w.X + w.Width);
        var bottom = words.Max(w => w.Y + w.Height);
        return new OcrTextBlock(
            string.Join(' ', words.Select(w => w.Text)),
            1f,
            new BoundingBox((int)x, (int)y, Math.Max(1, (int)(right - x)), Math.Max(1, (int)(bottom - y))));
    }
}
