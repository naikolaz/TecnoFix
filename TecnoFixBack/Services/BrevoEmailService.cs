using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using TecnoFixBack.DTOs;
using TecnoFixBack.Interfaces;

namespace TecnoFixBack.Services;

public class BrevoEmailService : IEmailService
{
    private const string BrevoApiUrl = "https://api.brevo.com/v3/smtp/email";

    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;

    public BrevoEmailService(IConfiguration config, HttpClient httpClient)
    {
        _config = config;
        _httpClient = httpClient;
    }

    public async Task SendEmailAsync(string recipient, string subject, string htmlMessage, EmailAttachmentDto? attachment = null)
    {
        var apiKey = _config["Brevo:ApiKey"];
        var fromEmail = _config["Brevo:FromEmail"];
        var fromName = _config["Brevo:FromName"] ?? "Sistema TecnoFix";

        if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException("Faltan configurar Brevo:ApiKey y Brevo:FromEmail.");
        }

        var plainTextContent = Regex.Replace(htmlMessage, "<.*?>", string.Empty);

        var payload = new Dictionary<string, object?>
        {
            ["sender"] = new { name = fromName, email = fromEmail },
            ["to"] = new[] { new { email = recipient } },
            ["subject"] = subject,
            ["htmlContent"] = htmlMessage,
            ["textContent"] = plainTextContent
        };

        if (attachment != null)
        {
            payload["attachment"] = new[]
            {
                new
                {
                    content = Convert.ToBase64String(attachment.Content),
                    name = attachment.FileName
                }
            };
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, BrevoApiUrl);
        request.Headers.Add("api-key", apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            var detail = body.Length > 300 ? body[..300] : body;
            throw new Exception($"Brevo responded with HTTP status {(int)response.StatusCode}: {detail}");
        }
    }
}
