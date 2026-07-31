using Monitor.AF.Chat.Models;

namespace Monitor.AF.Chat.Services;

// Replace this service with an Azure-agent implementation. Keeping the UI behind
// IAgentChatService prevents credentials and agent-specific types reaching the browser.
public sealed class DemoAgentChatService : IAgentChatService
{
    public async Task<AgentResponse> SendAsync(
        IReadOnlyList<ChatMessage> conversation,
        CancellationToken cancellationToken)
    {
        await Task.Delay(700, cancellationToken);
        var last = conversation.Last().Content;
        var response = last.Contains("why", StringComparison.OrdinalIgnoreCase)
            ? "The deployment increased concurrent database work, but the configured pool stayed at 100 connections. Two replicas retained saturated pools after traffic shifted. Recycling them is the lowest-risk immediate mitigation."
            : "I’ve added that to the investigation context. The telemetry still supports the proposed rolling recycle, and I’ll verify all health signals before declaring recovery.";

        return new AgentResponse(new(ChatRole.Agent, response, DateTimeOffset.Now));
    }

    public async Task<ChatMessage> ApproveAsync(string proposalId, CancellationToken cancellationToken)
    {
        await Task.Delay(1_100, cancellationToken);
        return new ChatMessage(
            ChatRole.Agent,
            "Approved action completed. Both replicas recycled successfully. P95 latency is trending down from 2.8s to 640ms; I’m continuing the five-minute verification window.",
            DateTimeOffset.Now);
    }
}
