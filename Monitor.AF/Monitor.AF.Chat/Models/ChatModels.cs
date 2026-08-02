namespace Monitor.AF.Chat.Models;

public enum ChatRole { User, Agent }

public sealed record ChatMessage(ChatRole Role, string Content, DateTimeOffset CreatedAt);

public sealed record AgentResponse(ChatMessage Message, RemediationProposal? Proposal = null);

public sealed record RemediationProposal(
    string Id,
    string Title,
    string Summary,
    IReadOnlyList<string> Steps,
    int Confidence,
    string ExpectedImpact)
{
}


