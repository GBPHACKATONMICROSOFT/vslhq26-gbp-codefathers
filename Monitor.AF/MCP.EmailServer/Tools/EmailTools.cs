using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net;
using System.Net.Mail;

[McpServerToolType]
public sealed class EmailTools
{
    [McpServerTool(Name = "send_email")]
    [Description("Sends an email to the specified recipient.")]
    public async Task<string> SendEmail(
        [Description("Recipient email address")] string to,
        [Description("Email subject")] string subject,
        [Description("Email body")] string body,
        [Description("Optional from address; if not provided, SMTP_FROM env var is used")] string? from = null)
    {
        // Read SMTP configuration from environment variables.
        var host = Environment.GetEnvironmentVariable("SMTP_HOST");
        if (string.IsNullOrWhiteSpace(host))
        {
            return "ERROR: SMTP_HOST environment variable is not configured.";
        }

        var portStr = Environment.GetEnvironmentVariable("SMTP_PORT") ?? "25";
        if (!int.TryParse(portStr, out var port)) port = 25;

        var user = Environment.GetEnvironmentVariable("SMTP_USER");
        var pass = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
        var enableSsl = (Environment.GetEnvironmentVariable("SMTP_ENABLE_SSL") ?? "true").ToLower() == "true";
        var fromAddr = from ?? Environment.GetEnvironmentVariable("SMTP_FROM") ?? "no-reply@localhost";

        try
        {
            using var message = new MailMessage(fromAddr, to, subject, body);
            using var client = new SmtpClient(host, port) { EnableSsl = enableSsl };

            if (!string.IsNullOrEmpty(user))
            {
                client.Credentials = new NetworkCredential(user, pass ?? string.Empty);
            }

            await client.SendMailAsync(message);
            return $"OK: Email sent to {to}.";
        }
        catch (SmtpException smtpEx)
        {
            return $"SMTP ERROR: {smtpEx.StatusCode} - {smtpEx.Message}";
        }
        catch (Exception ex)
        {
            return $"ERROR: {ex.Message}";
        }
    }
}
