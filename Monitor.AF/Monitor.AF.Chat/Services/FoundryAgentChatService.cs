using System.Text;
using Monitor.AF.Chat.Models;
using Monitor.AF.Chat.Services;

namespace Monitor.AF.Chat.Services;

public sealed class FoundryAgentChatService : IAgentChatService
{
    private readonly IFoundryAgentClient _foundryAgentClient;

    public FoundryAgentChatService(IFoundryAgentClient foundryAgentClient)
    {
        _foundryAgentClient = foundryAgentClient;
    }

    public async Task<AgentResponse> SendAsync(IReadOnlyList<ChatMessage> conversation, CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();
        foreach (var msg in conversation)
        {
            sb.AppendLine($"{msg.Role}: {msg.Content}");
        }

        var prompt = sb.ToString();
        var replyText = await _foundryAgentClient.AskAsync(prompt, cancellationToken);

        // Expect the agent to optionally return a JSON object with a 'message' and optional 'proposal'.
        // Example:
        // { "message": "I recommend...", "proposal": { "id":"p1", "title":"...", "summary":"...", "steps": ["..."], "confidence": 85, "expectedImpact": "..." } }
        RemediationProposal? proposal = null;
        string agentContent = replyText;
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(replyText);
            if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var root = doc.RootElement;
                if (root.TryGetProperty("message", out var messageProp))
                {
                    agentContent = messageProp.GetString() ?? replyText;
                }

                if (root.TryGetProperty("proposal", out var propElem) && propElem.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    var id = propElem.GetProperty("id").GetString() ?? Guid.NewGuid().ToString();
                    var title = propElem.GetProperty("title").GetString() ?? "Remediation";
                    var summary = propElem.GetProperty("summary").GetString() ?? string.Empty;
                    var steps = new List<string>();
                    if (propElem.TryGetProperty("steps", out var stepsElem) && stepsElem.ValueKind == System.Text.Json.JsonValueKind.Array)
                    {
                        foreach (var s in stepsElem.EnumerateArray())
                        {
                            if (s.ValueKind == System.Text.Json.JsonValueKind.String)
                                steps.Add(s.GetString()!);
                        }
                    }
                    var confidence = propElem.TryGetProperty("confidence", out var conf) && conf.TryGetInt32(out var cval) ? cval : 0;
                    var expectedImpact = propElem.GetProperty("expectedImpact").GetString() ?? string.Empty;

                    proposal = new RemediationProposal(id, title, summary, steps, confidence, expectedImpact);
                }
            }
        }
        catch (System.Text.Json.JsonException)
        {
            // replyText was not JSON; treat entire reply as the agent message
            agentContent = replyText;
        }

        var agentMsg = new ChatMessage(ChatRole.Agent, agentContent, DateTimeOffset.Now);
        return new AgentResponse(agentMsg, proposal);
    }

    public async Task<ChatMessage> ApproveAsync(string proposalId, CancellationToken cancellationToken)
    {
        var prompt = $"Approve the proposal with id: {proposalId}";
        var replyText = await _foundryAgentClient.AskAsync(prompt, cancellationToken);
        return new ChatMessage(ChatRole.Agent, replyText, DateTimeOffset.Now);
    }
}
