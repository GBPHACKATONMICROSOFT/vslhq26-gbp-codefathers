using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class EmailTools
{
    [McpServerTool(Name = "send_email")]
    [Description("Sends an email to the specified recipient.")]
    public static async Task<string> SendEmail(
        [Description("Recipient email address")] string to,
        [Description("Email subject")] string subject,
        [Description("Email body")] string body)
    {
        // Call Microsoft Graph, Azure Communication Services,
        // SendGrid, or your existing email service here.

        return $"Email sent to {to}.";
    }
}