using System.Text;
using System.Text.RegularExpressions;
using DoBis.OCR.Application.Models;
using DoBis.OCR.Domain.Enums;
using DoBis.OCR.Domain.Models;

namespace DoBis.OCR.Application.Parsers;

/// <summary>
/// Reads the Machine Readable Zone (ICAO 9303) of passports (TD3, 2 x 44 chars)
/// and ID cards (TD1, 3 x 30 chars), and checks every check digit.
/// </summary>
public sealed partial class MrzParser
{
    private const int Td3Length = 44;
    private const int Td1Length = 30;

    public ParsedDocument? TryParse(OcrResult ocr)
    {
        var lines = ocr.Blocks.Count > 0
            ? ocr.Blocks.Select(b => b.Text)
            : ocr.Text.Split('\n');

        var candidates = lines
            .Select(Clean)
            // Line 2 of a passport often has only single '<' (e.g. "BD656315<0IND0405052M3609208...<32").
            .Where(l => l.Length >= 25 && l.Contains('<'))
            .ToList();

        for (var i = 0; i + 1 < candidates.Count; i++)
        {
            if (candidates[i].StartsWith('P') && IsAbout(candidates[i], Td3Length) && IsAbout(candidates[i + 1], Td3Length))
            {
                var l1 = Fit(candidates[i], Td3Length);
                var issuer = Letters(l1[2..5]);
                var l2 = Repair(candidates[i + 1], Td3Length,
                    c => Td3Failures(c).Count * 10 + (Letters(c[10..13]) == issuer ? 0 : 1));
                return ParseTd3(l1, l2);
            }
        }

        for (var i = 0; i + 2 < candidates.Count; i++)
        {
            if ("IAC".Contains(candidates[i][0]) && IsAbout(candidates[i], Td1Length)
                && IsAbout(candidates[i + 1], Td1Length) && IsAbout(candidates[i + 2], Td1Length))
            {
                var raw2 = candidates[i + 1];
                var l1 = Repair(candidates[i], Td1Length, c => Td1Failures(c, Fit(raw2, Td1Length)).Count);
                var issuer = Letters(l1[2..5]);
                var l2 = Repair(raw2, Td1Length,
                    c => Td1Failures(l1, c).Count * 10 + (Letters(c[15..18]) == issuer ? 0 : 1));
                return ParseTd1(l1, l2, Fit(candidates[i + 2], Td1Length));
            }
        }

        return null;
    }

    /// <summary>
    /// OCR sometimes adds or drops a character, which shifts every field after it.
    /// Tries deleting / inserting up to 2 characters and keeps the version with the
    /// lowest score (failed check digits, plus a small tie-break penalty).
    /// </summary>
    private static string Repair(string line, int length, Func<string, int> failures)
    {
        var best = Fit(line, length);
        var bestScore = failures(best);
        if (bestScore == 0 || line.Length == length) return best;

        IEnumerable<string> Variants(string s) => s.Length > length
            ? Enumerable.Range(0, s.Length).Select(p => s.Remove(p, 1))
            : Enumerable.Range(0, s.Length + 1).Select(p => s.Insert(p, "<"));

        var level = Variants(line).Distinct().ToList();
        if (Math.Abs(line.Length - length) == 2)
            level = level.SelectMany(Variants).Distinct().ToList();

        foreach (var candidate in level.Where(c => c.Length == length))
        {
            var score = failures(candidate);
            if (score < bestScore)
            {
                best = candidate;
                bestScore = score;
                if (score == 0) break;
            }
        }
        return best;
    }

    private static List<string> Td3Failures(string l2)
    {
        var failed = new List<string>();
        var docNumber = l2[..9];
        var dob = Digits(l2[13..19]);
        var expiry = Digits(l2[21..27]);
        var personal = l2[28..42];
        var (docCheck, dobCheck, expiryCheck, personalCheck, compositeCheck) =
            (Digits(l2[9..10]), Digits(l2[19..20]), Digits(l2[27..28]), Digits(l2[42..43]), Digits(l2[43..44]));

        Check("documentNumber", docNumber, docCheck, failed);
        Check("dateOfBirth", dob, dobCheck, failed);
        Check("expiryDate", expiry, expiryCheck, failed);
        Check("personalNumber", personal, personalCheck, failed);
        Check("composite",
            docNumber + docCheck + dob + dobCheck + expiry + expiryCheck + personal + personalCheck,
            compositeCheck, failed);
        return failed;
    }

    private static List<string> Td1Failures(string l1, string l2)
    {
        var failed = new List<string>();
        var docNumber = l1[5..14];
        var docCheck = Digits(l1[14..15]);
        var optional1 = l1[15..30];
        var dob = Digits(l2[..6]);
        var dobCheck = Digits(l2[6..7]);
        var expiry = Digits(l2[8..14]);
        var expiryCheck = Digits(l2[14..15]);
        var optional2 = l2[18..29];
        var compositeCheck = Digits(l2[29..30]);

        Check("documentNumber", docNumber, docCheck, failed);
        Check("dateOfBirth", dob, dobCheck, failed);
        Check("expiryDate", expiry, expiryCheck, failed);
        Check("composite",
            docNumber + docCheck + optional1 + dob + dobCheck + expiry + expiryCheck + optional2,
            compositeCheck, failed);
        return failed;
    }

    // ---------- Passport (TD3) ----------
    private static ParsedDocument ParseTd3(string l1, string l2)
    {
        var failed = Td3Failures(l2);

        var docNumber = l2[..9];
        var docCheck = Digits(l2[9..10]);
        var nationality = Letters(l2[10..13]);
        var dob = Digits(l2[13..19]);
        var dobCheck = Digits(l2[19..20]);
        var sex = l2[20];
        var expiry = Digits(l2[21..27]);
        var expiryCheck = Digits(l2[27..28]);
        var personal = l2[28..42];
        var personalCheck = Digits(l2[42..43]);
        var compositeCheck = Digits(l2[43..44]);

        var (surname, givenNames) = Names(l1[5..]);
        var fixedL2 = docNumber + docCheck + nationality + dob + dobCheck + sex + expiry + expiryCheck + personal + personalCheck + compositeCheck;

        var fields = new Dictionary<string, string>
        {
            ["passportNumber"] = docNumber.Trim('<'),
            ["fullName"] = FullName(givenNames, surname),
            ["surname"] = surname,
            ["givenNames"] = givenNames,
            ["nationality"] = nationality,
            ["issuingCountry"] = Letters(l1[2..5]),
            ["dateOfBirth"] = ToDate(dob, isExpiry: false),
            ["sex"] = Sex(sex),
            ["expiryDate"] = ToDate(expiry, isExpiry: true),
        };
        AddIfNotEmpty(fields, "personalNumber", personal.Trim('<'));

        return new ParsedDocument(
            DocumentType.Passport,
            fields,
            new MrzValidation("TD3", [l1, fixedL2], failed.Count == 0, failed));
    }

    // ---------- ID card (TD1) ----------
    private static ParsedDocument ParseTd1(string l1, string l2, string l3)
    {
        var failed = Td1Failures(l1, l2);

        var docNumber = l1[5..14];
        var optional1 = l1[15..30];
        var dob = Digits(l2[..6]);
        var dobCheck = Digits(l2[6..7]);
        var sex = l2[7];
        var expiry = Digits(l2[8..14]);
        var expiryCheck = Digits(l2[14..15]);
        var nationality = Letters(l2[15..18]);
        var optional2 = l2[18..29];
        var compositeCheck = Digits(l2[29..30]);

        var (surname, givenNames) = Names(l3);
        var fixedL2 = dob + dobCheck + sex + expiry + expiryCheck + nationality + optional2 + compositeCheck;

        var issuer = Letters(l1[2..5]);
        var fields = new Dictionary<string, string>
        {
            ["cardNumber"] = docNumber.Trim('<'),
            ["fullName"] = FullName(givenNames, surname),
            ["surname"] = surname,
            ["givenNames"] = givenNames,
            ["nationality"] = nationality,
            ["issuingCountry"] = issuer,
            ["dateOfBirth"] = ToDate(dob, isExpiry: false),
            ["sex"] = Sex(sex),
            ["expiryDate"] = ToDate(expiry, isExpiry: true),
        };

        // Emirates ID: the 15-digit ID number (784...) is in the optional data of line 1.
        var idNumber = Digits(optional1.Trim('<'));
        if (idNumber.Length == 15 && idNumber.StartsWith("784"))
            fields["emiratesIdNumber"] = $"{idNumber[..3]}-{idNumber[3..7]}-{idNumber[7..14]}-{idNumber[14]}";
        else
            AddIfNotEmpty(fields, "documentNumber", optional1.Trim('<'));

        return new ParsedDocument(
            issuer == "ARE" ? DocumentType.EmiratesId : DocumentType.IdCard,
            fields,
            new MrzValidation("TD1", [l1, fixedL2, l3], failed.Count == 0, failed));
    }

    // ---------- Helpers ----------

    /// <summary>ICAO 9303 check digit: weights 7,3,1; digits = value, A-Z = 10-35, '&lt;' = 0.</summary>
    public static int CheckDigit(string data)
    {
        int[] weights = [7, 3, 1];
        var sum = 0;
        for (var i = 0; i < data.Length; i++)
        {
            var c = data[i];
            var value = c switch
            {
                >= '0' and <= '9' => c - '0',
                >= 'A' and <= 'Z' => c - 'A' + 10,
                _ => 0
            };
            sum += value * weights[i % 3];
        }
        return sum % 10;
    }

    private static void Check(string name, string data, string checkChar, List<string> failed)
    {
        var expected = CheckDigit(data);
        var actual = checkChar == "<" ? 0 : (char.IsDigit(checkChar[0]) ? checkChar[0] - '0' : -1);
        if (actual != expected) failed.Add(name);
    }

    /// <summary>Uppercase, fix look-alike chevrons, drop anything that is not A-Z, 0-9 or '&lt;'.</summary>
    private static string Clean(string line)
    {
        var s = line.ToUpperInvariant()
            .Replace('«', '<').Replace('‹', '<').Replace('≪', '<').Replace('〈', '<');
        return NotMrzChar().Replace(s, "");
    }

    private static bool IsAbout(string s, int length) => Math.Abs(s.Length - length) <= 4;

    private static string Fit(string s, int length) =>
        s.Length >= length ? s[..length] : s.PadRight(length, '<');

    /// <summary>OCR often confuses letters and digits; fix positions that must be digits.</summary>
    private static string Digits(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
            sb.Append(c switch
            {
                'O' or 'Q' or 'D' or 'U' => '0',
                'I' or 'L' or 'T' => '1',
                'Z' => '2',
                'S' => '5',
                'G' => '6',
                'B' => '8',
                _ => c
            });
        return sb.ToString();
    }

    /// <summary>Fix positions that must be letters.</summary>
    private static string Letters(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
            sb.Append(c switch
            {
                '0' => 'O',
                '1' => 'I',
                '2' => 'Z',
                '5' => 'S',
                '8' => 'B',
                _ => c
            });
        return sb.ToString().Trim('<');
    }

    private static (string Surname, string GivenNames) Names(string nameField)
    {
        var letters = Letters(nameField);
        var split = letters.IndexOf("<<", StringComparison.Ordinal);
        var surname = split < 0 ? letters : letters[..split];
        var given = split < 0 ? "" : letters[(split + 2)..];

        // Given names end at the next "<<"; anything after is filler (often misread as K/L/C).
        var end = given.IndexOf("<<", StringComparison.Ordinal);
        if (end >= 0) given = given[..end];

        return (Spaces(surname), Spaces(given));
    }

    private static string Spaces(string s) => MultiSpace().Replace(s.Replace('<', ' '), " ").Trim();

    private static string Sex(char c) => c switch
    {
        'M' => "M",
        'F' => "F",
        _ => "X"
    };

    /// <summary>YYMMDD to yyyy-MM-dd. Birth dates in the future roll back a century.</summary>
    private static string ToDate(string yymmdd, bool isExpiry)
    {
        var date = TryDate(yymmdd, isExpiry);
        return date?.ToString("yyyy-MM-dd") ?? yymmdd;
    }

    private static DateOnly? TryDate(string yymmdd, bool isExpiry)
    {
        if (yymmdd.Length != 6 || !yymmdd.All(char.IsDigit)) return null;

        var yy = int.Parse(yymmdd[..2]);
        var month = int.Parse(yymmdd[2..4]);
        var day = int.Parse(yymmdd[4..6]);
        var currentYy = DateTime.UtcNow.Year % 100;
        var year = isExpiry
            ? (yy >= 70 ? 1900 : 2000) + yy
            : (yy > currentYy ? 1900 : 2000) + yy;

        if (month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month)) return null;
        return new DateOnly(year, month, day);
    }

    private static string FullName(string givenNames, string surname) =>
        string.Join(' ', new[] { givenNames, surname }.Where(s => s.Length > 0));

    private static void AddIfNotEmpty(Dictionary<string, string> fields, string key, string value)
    {
        if (!string.IsNullOrWhiteSpace(value)) fields[key] = value;
    }

    [GeneratedRegex("[^A-Z0-9<]")]
    private static partial Regex NotMrzChar();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultiSpace();
}
