using DoBis.OCR.Application.Exceptions;
using DoBis.OCR.Application.Models;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace DoBis.OCR.Infrastructure.Documents;

/// <summary>Word (.docx) and Excel (.xlsx): text is read directly. Table cells are joined with a column gap.</summary>
public static class OfficeDocumentReader
{
    private const int MinCharsBeforeImageOcr = 200;

    public static DocumentContent ReadWord(byte[] bytes, int maxPages)
    {
        try
        {
            using var doc = WordprocessingDocument.Open(new MemoryStream(bytes), false);
            var main = doc.MainDocumentPart ?? throw new DocumentValidationException("The Word file has no content.");
            var lines = new List<string>();

            foreach (var element in main.Document?.Body?.ChildElements ?? [])
            {
                if (element is W.Paragraph p)
                    lines.Add(p.InnerText);
                else if (element is W.Table table)
                    lines.AddRange(table.Elements<W.TableRow>().Select(r =>
                        string.Join(TextPageBuilder.ColumnGap, r.Elements<W.TableCell>().Select(c => c.InnerText.Trim()))));
            }

            var pages = new List<DocumentPage> { new(1, Text: TextPageBuilder.FromLines(lines)) };

            // Almost no text: probably a scan pasted into Word. OCR the embedded images instead.
            if (lines.Sum(l => l.Length) < MinCharsBeforeImageOcr)
            {
                foreach (var image in main.ImageParts.Take(maxPages - 1))
                {
                    using var stream = image.GetStream();
                    using var ms = new MemoryStream();
                    stream.CopyTo(ms);
                    pages.AddRange(ImageFileReader.ToPages(ms.ToArray(), pages.Count + 1, maxPages - pages.Count));
                }
            }

            return new DocumentContent(pages.Count > 1 ? "Word (with images)" : "Word", pages);
        }
        catch (Exception ex) when (ex is not DocumentValidationException)
        {
            throw new DocumentValidationException("The Word file could not be read. It may be damaged.");
        }
    }

    public static DocumentContent ReadExcel(byte[] bytes, int maxPages)
    {
        try
        {
            using var doc = SpreadsheetDocument.Open(new MemoryStream(bytes), false);
            var workbook = doc.WorkbookPart ?? throw new DocumentValidationException("The Excel file has no content.");
            var shared = workbook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(s => s.InnerText).ToList() ?? [];

            var pages = workbook.WorksheetParts
                .Take(maxPages)
                .Select((sheet, i) => new DocumentPage(i + 1, Text: TextPageBuilder.FromLines(
                    sheet.Worksheet.Descendants<Row>().Select(row => string.Join(TextPageBuilder.ColumnGap,
                        row.Elements<Cell>().Select(c => CellText(c, shared)).Where(t => t.Length > 0))))))
                .ToList();

            return new DocumentContent("Excel", pages);
        }
        catch (Exception ex) when (ex is not DocumentValidationException)
        {
            throw new DocumentValidationException("The Excel file could not be read. It may be damaged.");
        }
    }

    private static string CellText(Cell cell, List<string> shared)
    {
        if (cell.DataType?.Value == CellValues.SharedString && int.TryParse(cell.CellValue?.Text, out var i) && i < shared.Count)
            return shared[i].Trim();
        if (cell.DataType?.Value == CellValues.InlineString)
            return cell.InlineString?.InnerText.Trim() ?? "";
        return cell.CellValue?.Text.Trim() ?? "";
    }
}
