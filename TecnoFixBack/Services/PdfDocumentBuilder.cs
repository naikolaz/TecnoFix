using System.Globalization;
using System.Text;

namespace TecnoFixBack.Services;

public class PdfDocumentBuilder
{
    public const float PageWidth = 595f;
    public const float PageHeight = 842f;
    public const float Margin = 50f;
    public const float ContentWidth = PageWidth - 2 * Margin;
    private const float TopLimit = 60f;
    private const float BottomLimit = PageHeight - 70f;

    private static readonly short[] HelveticaWidths =
    [
        278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
        1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
        333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
        556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584, 761,
        556, 278, 222, 556, 333, 1000, 556, 556, 333, 1000, 667, 333, 1000, 278, 611, 278,
        278, 222, 222, 333, 333, 350, 556, 1000, 333, 1000, 500, 333, 944, 278, 500, 667,
        278, 333, 556, 556, 556, 556, 260, 556, 333, 737, 370, 556, 584, 333, 737, 333,
        400, 584, 333, 333, 333, 556, 537, 278, 333, 333, 365, 556, 834, 834, 834, 611,
        667, 667, 667, 667, 667, 667, 1000, 722, 667, 667, 667, 667, 278, 278, 278, 278,
        722, 722, 778, 778, 778, 778, 778, 584, 778, 722, 722, 722, 722, 667, 667, 611,
        556, 556, 556, 556, 556, 556, 889, 500, 556, 556, 556, 556, 278, 278, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 584, 611, 556, 556, 556, 556, 500, 556, 500
    ];

    private static readonly Encoding WinAnsiEncoding = CreateWinAnsiEncoding();

    private readonly List<StringBuilder> _pages = new();
    private int _currentPageIndex = -1;

    public float CursorY { get; set; }

    public int PageCount => _pages.Count;

    private StringBuilder CurrentPage => _pages[_currentPageIndex];

    public void AddPage()
    {
        _pages.Add(new StringBuilder());
        _currentPageIndex = _pages.Count - 1;
        CursorY = TopLimit;
    }

    public bool HasSpaceFor(float height)
    {
        return CursorY + height <= BottomLimit;
    }

    public void DrawText(string text, float x, float y, float fontSize, string color, bool bold = false)
    {
        CurrentPage
            .Append("BT ")
            .Append(bold ? "/F2 " : "/F1 ").Append(FormatNumber(fontSize)).Append(" Tf ")
            .Append(ToPdfColor(color)).Append(" rg ")
            .Append(FormatNumber(x)).Append(' ').Append(FormatNumber(PageHeight - y)).Append(" Td (")
            .Append(EscapeText(text)).Append(") Tj ET\n");
    }

    public void DrawRectangle(float x, float y, float width, float height, string fillColor)
    {
        CurrentPage
            .Append(ToPdfColor(fillColor)).Append(" rg ")
            .Append(FormatNumber(x)).Append(' ').Append(FormatNumber(PageHeight - y - height)).Append(' ')
            .Append(FormatNumber(width)).Append(' ').Append(FormatNumber(height)).Append(" re f\n");
    }

    public void DrawLine(float x1, float y1, float x2, float y2, string color, float lineWidth = 0.75f)
    {
        CurrentPage
            .Append(ToPdfColor(color)).Append(" RG ")
            .Append(FormatNumber(lineWidth)).Append(" w ")
            .Append(FormatNumber(x1)).Append(' ').Append(FormatNumber(PageHeight - y1)).Append(" m ")
            .Append(FormatNumber(x2)).Append(' ').Append(FormatNumber(PageHeight - y2)).Append(" l S\n");
    }

    public static float MeasureText(string text, float fontSize)
    {
        var widthUnits = 0;
        foreach (var code in WinAnsiEncoding.GetBytes(text))
        {
            if (code >= 32)
                widthUnits += HelveticaWidths[code - 32];
        }

        return widthUnits * fontSize / 1000f;
    }

    public static List<string> WrapText(string text, float fontSize, float maxWidth)
    {
        var lines = new List<string>();

        foreach (var paragraph in text.Replace("\r", string.Empty).Split('\n'))
        {
            var currentLine = string.Empty;

            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = currentLine.Length == 0 ? word : $"{currentLine} {word}";
                if (MeasureText(candidate, fontSize) <= maxWidth)
                {
                    currentLine = candidate;
                    continue;
                }

                if (currentLine.Length > 0)
                    lines.Add(currentLine);

                currentLine = word;
                while (MeasureText(currentLine, fontSize) > maxWidth)
                {
                    var fittingLength = CountFittingCharacters(currentLine, fontSize, maxWidth);
                    lines.Add(currentLine[..fittingLength]);
                    currentLine = currentLine[fittingLength..];
                }
            }

            lines.Add(currentLine);
        }

        return lines;
    }

    public byte[] Build(string footerText)
    {
        AddFooters(footerText);

        using var output = new MemoryStream();
        var objectOffsets = new List<long>();
        var pageObjectIds = Enumerable.Range(0, _pages.Count).Select(index => 5 + index * 2).ToList();

        void WriteObject(string body)
        {
            objectOffsets.Add(output.Position);
            WriteAscii(output, $"{objectOffsets.Count} 0 obj\n{body}\nendobj\n");
        }

        WriteAscii(output, "%PDF-1.4\n");
        WriteObject("<< /Type /Catalog /Pages 2 0 R >>");
        WriteObject($"<< /Type /Pages /Kids [{string.Join(' ', pageObjectIds.Select(id => $"{id} 0 R"))}] /Count {_pages.Count} >>");
        WriteObject("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        WriteObject("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");

        for (var index = 0; index < _pages.Count; index++)
        {
            var contentBytes = WinAnsiEncoding.GetBytes(_pages[index].ToString());
            WriteObject($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {FormatNumber(PageWidth)} {FormatNumber(PageHeight)}] " +
                        $"/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {pageObjectIds[index] + 1} 0 R >>");

            objectOffsets.Add(output.Position);
            WriteAscii(output, $"{objectOffsets.Count} 0 obj\n<< /Length {contentBytes.Length} >>\nstream\n");
            output.Write(contentBytes);
            WriteAscii(output, "\nendstream\nendobj\n");
        }

        var crossReferenceOffset = output.Position;
        var crossReference = new StringBuilder()
            .Append($"xref\n0 {objectOffsets.Count + 1}\n")
            .Append("0000000000 65535 f \n");
        foreach (var offset in objectOffsets)
            crossReference.Append(offset.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");

        crossReference
            .Append($"trailer\n<< /Size {objectOffsets.Count + 1} /Root 1 0 R >>\n")
            .Append($"startxref\n{crossReferenceOffset}\n%%EOF\n");
        WriteAscii(output, crossReference.ToString());

        return output.ToArray();
    }

    private void AddFooters(string footerText)
    {
        const float fontSize = 8.5f;
        const string footerColor = "#52606D";
        var footerY = PageHeight - 40f;

        for (var index = 0; index < _pages.Count; index++)
        {
            var pageText = $"Página {index + 1} de {_pages.Count}";
            _currentPageIndex = index;
            DrawLine(Margin, footerY - 14f, PageWidth - Margin, footerY - 14f, "#C7D6E6");
            DrawText(footerText, Margin, footerY, fontSize, footerColor);
            DrawText(pageText, PageWidth - Margin - MeasureText(pageText, fontSize), footerY, fontSize, footerColor);
        }
    }

    private static int CountFittingCharacters(string word, float fontSize, float maxWidth)
    {
        var length = 1;
        while (length < word.Length && MeasureText(word[..(length + 1)], fontSize) <= maxWidth)
            length++;

        return length;
    }

    private static string EscapeText(string text)
    {
        var escaped = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            switch (character)
            {
                case '\\':
                case '(':
                case ')':
                    escaped.Append('\\').Append(character);
                    break;
                case < ' ':
                    escaped.Append(' ');
                    break;
                default:
                    escaped.Append(character);
                    break;
            }
        }

        return escaped.ToString();
    }

    private static string ToPdfColor(string hexColor)
    {
        var hex = hexColor.TrimStart('#');
        var red = Convert.ToInt32(hex[..2], 16) / 255f;
        var green = Convert.ToInt32(hex[2..4], 16) / 255f;
        var blue = Convert.ToInt32(hex[4..6], 16) / 255f;
        return $"{FormatNumber(red)} {FormatNumber(green)} {FormatNumber(blue)}";
    }

    private static string FormatNumber(float value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static void WriteAscii(Stream output, string text)
    {
        output.Write(Encoding.ASCII.GetBytes(text));
    }

    private static Encoding CreateWinAnsiEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(1252, new EncoderReplacementFallback("?"), new DecoderReplacementFallback("?"));
    }
}
