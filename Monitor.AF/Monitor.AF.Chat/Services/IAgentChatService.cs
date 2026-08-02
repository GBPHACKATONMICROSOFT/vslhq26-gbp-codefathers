using Monitor.AF.Chat.Models;

namespace Monitor.AF.Chat.Services;

public interface IAgentChatService
{
    Task<AgentResponse> SendAsync(IReadOnlyList<ChatMessage> conversation, CancellationToken cancellationToken);
    Task<ChatMessage> ApproveAsync(string proposalId, CancellationToken cancellationToken);
}
