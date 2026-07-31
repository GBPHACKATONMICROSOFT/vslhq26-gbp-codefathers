using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Net;
using System.Net.Mail;

[McpServerToolType]
public sealed class EmailTools(ILogger<EmailTools> logger)
{
    [McpServerTool(Name = "send_email")]
    [Description("Sends an email using the SMTP account configured for this MCP server.")]
    public async Task<string> SendEmail(
        [Description("Recipient email address, for example person@example.com")] string to,
        [Description("Email subject (maximum 200 characters)")] string subject,
        [Description("Email body (maximum 20,000 characters)")] string body,
        [Description("Set to true when the body contains HTML; defaults to plain text")] bool isHtml = false,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateRequest(to, subject, body);
        if (validationError is not null)
        {
            return $"ERROR: {validationError}";
        }

        var host = Environment.GetEnvironmentVariable("SMTP_HOST");
        var from = Environment.GetEnvironmentVariable("SMTP_FROM");

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            logger.LogError("Email is not configured. SMTP_HOST and SMTP_FROM are required.");
            return "ERROR: Email is not configured on the server.";
        }

        if (!TryParseAddress(from, out var fromAddress))
        {
            logger.LogError("SMTP_FROM is not a valid email address.");
            return "ERROR: The configured sender address is invalid.";
        }

        TryParseAddress(to, out var recipientAddress);
        var port = ParsePort(Environment.GetEnvironmentVariable("SMTP_PORT"));
        var user = Environment.GetEnvironmentVariable("SMTP_USER");
        var password = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
        var enableSsl = !bool.TryParse(
            Environment.GetEnvironmentVariable("SMTP_ENABLE_SSL"), out var ssl) || ssl;

        try
        {
            using var message = new MailMessage(fromAddress!, recipientAddress!)
            {
                Subject = subject.Trim(),
                Body = body,
                IsBodyHtml = isHtml
            };

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                UseDefaultCredentials = false,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            if (!string.IsNullOrWhiteSpace(user))
            {
                client.Credentials = new NetworkCredential(user, password ?? string.Empty);
            }

            await client.SendMailAsync(message, cancellationToken);
            logger.LogInformation("Email sent to {Recipient} with subject {Subject}", to, subject);
            return $"Email sent successfully to {recipientAddress!.Address}.";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Email send to {Recipient} was cancelled.", to);
            return "ERROR: Email sending was cancelled.";
        }
        catch (SmtpException ex)
        {
            logger.LogError(ex, "SMTP rejected the email to {Recipient}. Status: {StatusCode}", to, ex.StatusCode);
            return $"ERROR: The email provider rejected the message ({ex.StatusCode}).";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Recipient}.", to);
            return "ERROR: The email could not be sent.";
        }
    }

    private static string? ValidateRequest(string to, string subject, string body)
    {
        if (!TryParseAddress(to, out _)) return "The recipient email address is invalid.";
        if (string.IsNullOrWhiteSpace(subject)) return "The subject is required.";
        if (subject.Length > 200) return "The subject cannot exceed 200 characters.";
        if (subject.Contains('\r') || subject.Contains('\n')) return "The subject cannot contain line breaks.";
        if (string.IsNullOrWhiteSpace(body)) return "The body is required.";
        if (body.Length > 20_000) return "The body cannot exceed 20,000 characters.";
        return null;
    }

    private static bool TryParseAddress(string? value, out MailAddress? address)
    {
        address = null;
        if (string.IsNullOrWhiteSpace(value)) return false;

        try
        {
            address = new MailAddress(value.Trim());
            return string.Equals(address.Address, value.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static int ParsePort(string? value) =>
        int.TryParse(value, out var port) && port is > 0 and <= 65_535 ? port : 587;
}
