using System.Globalization;
using TecnoFixBack.Interfaces;
using TecnoFixBack.Models;

namespace TecnoFixBack.Services;

public class OrderLogPdfService : IOrderLogPdfService
{
    private const string PrimaryColor = "#064789";
    private const string TextColor = "#102A43";
    private const string MutedColor = "#52606D";
    private const string BorderColor = "#C7D6E6";
    private const string BackgroundColor = "#EBF2FA";
    private const string HeaderTextColor = "#FFFFFF";
    private const string NotProvidedText = "No informado";

    private const float LabelWidth = 130f;
    private const float BodyFontSize = 10f;
    private const float BodyLineHeight = 14f;
    private const float TableFontSize = 8.5f;
    private const float TableLineHeight = 11f;
    private const float CellPadding = 5f;

    private static readonly (string Title, float Width)[] LogColumns =
    [
        ("Fecha y hora", 78f),
        ("Estado", 82f),
        ("Responsable", 100f),
        ("Detalle", PdfDocumentBuilder.ContentWidth - 260f)
    ];

    private static readonly NumberFormatInfo ChileanNumberFormat = new() { NumberGroupSeparator = "." };
    private static readonly TimeZoneInfo ChileTimeZone = FindChileTimeZone();

    public byte[] CreateOrderLogPdf(Order order)
    {
        var pdf = new PdfDocumentBuilder();
        pdf.AddPage();

        DrawHeader(pdf, order);

        DrawSectionTitle(pdf, "Datos del cliente");
        DrawField(pdf, "Nombre", order.client.name);
        DrawField(pdf, "Correo electrónico", order.client.email);
        DrawField(pdf, "RUT", order.client.RUT ?? NotProvidedText);
        DrawField(pdf, "Teléfono", order.client.telephoneNumber ?? NotProvidedText);

        DrawSectionTitle(pdf, "Datos del equipo");
        DrawField(pdf, "Tipo de equipo", order.deviceType);
        DrawField(pdf, "Marca y modelo", order.brandAndModel);
        DrawField(pdf, "Número de serie", ValueOrNotProvided(order.serialNumber));
        DrawField(pdf, "Accesorios entregados", ValueOrNotProvided(order.accessories));
        DrawField(pdf, "Fecha de ingreso", FormatDateTime(order.createdAt));

        DrawSectionTitle(pdf, "Falla reportada");
        DrawParagraph(pdf, order.issueDescription);

        DrawSectionTitle(pdf, "Presupuesto");
        DrawBudget(pdf, order);

        DrawSectionTitle(pdf, "Bitácora de la orden", spaceAfter: 6f);
        DrawLogTable(pdf, order);

        return pdf.Build($"TecnoFix · Bitácora de la orden N° {order.id}");
    }

    private static void DrawHeader(PdfDocumentBuilder pdf, Order order)
    {
        const float headerHeight = 104f;
        var issuedAt = $"Emitida el {FormatDateTime(DateTime.UtcNow)}";

        pdf.DrawRectangle(0, 0, PdfDocumentBuilder.PageWidth, headerHeight, PrimaryColor);
        pdf.DrawText("TecnoFix", PdfDocumentBuilder.Margin, 40f, 20f, HeaderTextColor, bold: true);
        pdf.DrawText(issuedAt, PdfDocumentBuilder.PageWidth - PdfDocumentBuilder.Margin - PdfDocumentBuilder.MeasureText(issuedAt, 9f),
            38f, 9f, HeaderTextColor);
        pdf.DrawText($"Bitácora de la orden N° {order.id}", PdfDocumentBuilder.Margin, 66f, 15f, HeaderTextColor, bold: true);
        pdf.DrawText($"Estado actual: {order.status}", PdfDocumentBuilder.Margin, 87f, 11f, HeaderTextColor);

        pdf.CursorY = headerHeight + 14f;
    }

    private static void DrawSectionTitle(PdfDocumentBuilder pdf, string title, float spaceAfter = 16f)
    {
        if (!pdf.HasSpaceFor(54f))
            pdf.AddPage();

        pdf.CursorY += 16f;
        pdf.DrawText(title, PdfDocumentBuilder.Margin, pdf.CursorY, 12f, PrimaryColor, bold: true);
        pdf.CursorY += 6f;
        pdf.DrawLine(PdfDocumentBuilder.Margin, pdf.CursorY, PdfDocumentBuilder.PageWidth - PdfDocumentBuilder.Margin, pdf.CursorY, BorderColor);
        pdf.CursorY += spaceAfter;
    }

    private static void DrawField(PdfDocumentBuilder pdf, string label, string value, bool boldValue = false)
    {
        var valueX = PdfDocumentBuilder.Margin + LabelWidth;
        var lines = PdfDocumentBuilder.WrapText(value, BodyFontSize, PdfDocumentBuilder.ContentWidth - LabelWidth);

        if (!pdf.HasSpaceFor(lines.Count * BodyLineHeight))
            pdf.AddPage();

        pdf.DrawText(label, PdfDocumentBuilder.Margin, pdf.CursorY, BodyFontSize, MutedColor);
        foreach (var line in lines)
        {
            pdf.DrawText(line, valueX, pdf.CursorY, BodyFontSize, TextColor, boldValue);
            pdf.CursorY += BodyLineHeight;
        }

        pdf.CursorY += 2f;
    }

    private static void DrawParagraph(PdfDocumentBuilder pdf, string text)
    {
        foreach (var line in PdfDocumentBuilder.WrapText(text, BodyFontSize, PdfDocumentBuilder.ContentWidth))
        {
            if (!pdf.HasSpaceFor(BodyLineHeight))
                pdf.AddPage();

            pdf.DrawText(line, PdfDocumentBuilder.Margin, pdf.CursorY, BodyFontSize, TextColor);
            pdf.CursorY += BodyLineHeight;
        }
    }

    private static void DrawBudget(PdfDocumentBuilder pdf, Order order)
    {
        if (order.laborCost is null || order.partsCost is null)
        {
            DrawParagraph(pdf, "La orden no tiene un presupuesto registrado.");
            return;
        }

        DrawField(pdf, "Diagnóstico técnico", ValueOrNotProvided(order.diagnosis));
        DrawField(pdf, "Mano de obra", FormatCurrency(order.laborCost.Value));
        DrawField(pdf, "Repuestos", FormatCurrency(order.partsCost.Value));
        DrawField(pdf, "Total", FormatCurrency(order.laborCost.Value + order.partsCost.Value), boldValue: true);
    }

    private static void DrawLogTable(PdfDocumentBuilder pdf, Order order)
    {
        DrawLogTableHeader(pdf);

        var entries = order.history.OrderByDescending(log => log.date).ThenByDescending(log => log.id);
        foreach (var log in entries)
        {
            var cells = new[]
            {
                FormatDateTime(log.date),
                log.newStatus ?? "-",
                FormatResponsible(log),
                string.IsNullOrWhiteSpace(log.comment) ? log.action : $"{log.action}\nComentario: {log.comment}"
            };

            var wrappedCells = cells
                .Select((text, column) => PdfDocumentBuilder.WrapText(text, TableFontSize, LogColumns[column].Width - 2 * CellPadding))
                .ToList();
            var rowHeight = wrappedCells.Max(lines => lines.Count) * TableLineHeight + 2 * CellPadding;

            if (!pdf.HasSpaceFor(rowHeight))
            {
                pdf.AddPage();
                DrawLogTableHeader(pdf);
            }

            var cellX = PdfDocumentBuilder.Margin;
            for (var column = 0; column < LogColumns.Length; column++)
            {
                var lineY = pdf.CursorY + CellPadding + TableFontSize;
                foreach (var line in wrappedCells[column])
                {
                    pdf.DrawText(line, cellX + CellPadding, lineY, TableFontSize, TextColor);
                    lineY += TableLineHeight;
                }

                cellX += LogColumns[column].Width;
            }

            pdf.CursorY += rowHeight;
            pdf.DrawLine(PdfDocumentBuilder.Margin, pdf.CursorY, PdfDocumentBuilder.PageWidth - PdfDocumentBuilder.Margin, pdf.CursorY, BorderColor, 0.5f);
        }
    }

    private static void DrawLogTableHeader(PdfDocumentBuilder pdf)
    {
        const float headerHeight = 20f;

        pdf.DrawRectangle(PdfDocumentBuilder.Margin, pdf.CursorY, PdfDocumentBuilder.ContentWidth, headerHeight, BackgroundColor);

        var cellX = PdfDocumentBuilder.Margin;
        foreach (var (title, width) in LogColumns)
        {
            pdf.DrawText(title, cellX + CellPadding, pdf.CursorY + 13.5f, TableFontSize, PrimaryColor, bold: true);
            cellX += width;
        }

        pdf.CursorY += headerHeight;
    }

    private static string FormatResponsible(OrderLog log)
    {
        if (log.user is null)
            return "No registrado";

        return log.user.role is null ? log.user.name : $"{log.user.name} ({log.user.role.name})";
    }

    private static string ValueOrNotProvided(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? NotProvidedText : value;
    }

    private static string FormatCurrency(decimal amount)
    {
        return $"${amount.ToString("#,0", ChileanNumberFormat)}";
    }

    private static string FormatDateTime(DateTime utcDate)
    {
        var chileDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcDate, DateTimeKind.Utc), ChileTimeZone);
        return chileDate.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
    }

    private static TimeZoneInfo FindChileTimeZone()
    {
        return TimeZoneInfo.TryFindSystemTimeZoneById("America/Santiago", out var timeZone) ? timeZone : TimeZoneInfo.Utc;
    }
}
