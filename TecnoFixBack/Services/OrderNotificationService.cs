using System.Net;
using TecnoFixBack.DTOs;
using TecnoFixBack.Interfaces;
using TecnoFixBack.Models;

namespace TecnoFixBack.Services;

public class OrderNotificationService : IOrderNotificationService
{
    private readonly IEmailService _emailService;
    private readonly IOrderLogPdfService _orderLogPdfService;

    public OrderNotificationService(IEmailService emailService, IOrderLogPdfService orderLogPdfService)
    {
        _emailService = emailService;
        _orderLogPdfService = orderLogPdfService;
    }

    public async Task SendReadyForPickupAsync(Order order, string comment)
    {
        var attachment = new EmailAttachmentDto
        {
            FileName = $"Bitacora_Orden_{order.id}.pdf",
            Content = _orderLogPdfService.CreateOrderLogPdf(order),
            ContentType = "application/pdf"
        };

        var subject = $"Su equipo está listo para retiro - Orden N° {order.id}";
        await _emailService.SendEmailAsync(order.client.email, subject, BuildReadyForPickupMessage(order, comment), attachment);
    }

    private static string BuildReadyForPickupMessage(Order order, string comment)
    {
        var clientName = WebUtility.HtmlEncode(order.client.name);
        var device = WebUtility.HtmlEncode($"{order.deviceType} {order.brandAndModel}");
        var technicianComment = WebUtility.HtmlEncode(comment).Replace("\n", "<br>");

        return $@"
            <!DOCTYPE html>
            <html lang='es'>
            <head>
                <meta charset='UTF-8'>
                <style>
                    body {{ font-family: 'Segoe UI', Helvetica, Arial, sans-serif; background-color: #ebf2fa; margin: 0; padding: 20px; }}
                    .card {{ max-width: 550px; margin: 0 auto; background: #ffffff; border-radius: 8px; border: 1px solid #c7d6e6; overflow: hidden; }}
                    .header {{ background-color: #064789; color: #ffffff; padding: 24px; text-align: center; }}
                    .header h1 {{ margin: 0; font-size: 22px; font-weight: 700; }}
                    .body {{ padding: 32px; color: #102a43; line-height: 1.6; }}
                    .comment-box {{ background-color: #ebf2fa; border-left: 4px solid #064789; padding: 12px 16px; margin: 20px 0; border-radius: 6px; }}
                    .footer {{ background-color: #f8fafc; padding: 16px; text-align: center; font-size: 12px; color: #52606d; border-top: 1px solid #c7d6e6; }}
                </style>
            </head>
            <body>
                <div class='card'>
                    <div class='header'>
                        <h1>Sistema TecnoFix</h1>
                    </div>
                    <div class='body'>
                        <p>Estimado(a) <strong>{clientName}</strong>:</p>
                        <p>Le informamos que su equipo <strong>{device}</strong> (orden N°&nbsp;{order.id}) se encuentra <strong>listo para retiro</strong>.</p>
                        <div class='comment-box'>
                            <strong>Comentario del técnico:</strong><br>{technicianComment}
                        </div>
                        <p>Adjuntamos la bitácora de su orden en formato PDF, con el detalle de cada etapa de la reparación.</p>
                        <p>También puede revisar el seguimiento de su orden en la sección «Mis órdenes» de TecnoFix.</p>
                    </div>
                    <div class='footer'>
                        <p>© TecnoFix - Gestión de Servicio Técnico</p>
                    </div>
                </div>
            </body>
            </html>";
    }
}
