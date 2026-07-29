using System.ComponentModel;
using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;
using ModelContextProtocol.Server;

namespace MCP.Email;

[McpServerToolType]
public sealed class EmailTools(IConfiguration configuration)
{
    [McpServerTool, Description("Sends an email through Microsoft Graph using app credentials.")]
    public async Task<string> SendEmailAsync(
        [Description("Recipient email addresses separated by commas or semicolons.")] string to,
        [Description("Email subject.")] string subject,
        [Description("Email body content.")] string body,
        [Description("Set true to send as HTML. False sends plain text.")] bool isHtml = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(to))
        {
            return "At least one recipient is required.";
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            return "Subject is required.";
        }

        var tenantId = configuration["EmailMcp:TenantId"];
        var clientId = configuration["EmailMcp:ClientId"];
        var clientSecret = configuration["EmailMcp:ClientSecret"];
        var senderUserId = configuration["EmailMcp:SenderUserId"];

        if (string.IsNullOrWhiteSpace(tenantId)
            || string.IsNullOrWhiteSpace(clientId)
            || string.IsNullOrWhiteSpace(clientSecret)
            || string.IsNullOrWhiteSpace(senderUserId))
        {
            return "Missing EmailMcp settings. Required: TenantId, ClientId, ClientSecret, SenderUserId.";
        }

        var recipients = to
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(address => new Recipient
            {
                EmailAddress = new EmailAddress
                {
                    Address = address
                }
            })
            .ToList();

        if (recipients.Count == 0)
        {
            return "No valid recipients found.";
        }

        var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
        var graphClient = new GraphServiceClient(credential, new[] { "https://graph.microsoft.com/.default" });

        var message = new Message
        {
            Subject = subject,
            Body = new ItemBody
            {
                ContentType = isHtml ? BodyType.Html : BodyType.Text,
                Content = body
            },
            ToRecipients = recipients
        };

        await graphClient.Users[senderUserId].SendMail.PostAsync(
            new SendMailPostRequestBody
            {
                Message = message,
                SaveToSentItems = true
            },
            cancellationToken: cancellationToken);

        return $"Email sent to {recipients.Count} recipient(s).";
    }
}
