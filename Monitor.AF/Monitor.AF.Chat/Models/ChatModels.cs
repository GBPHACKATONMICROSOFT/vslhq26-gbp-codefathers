namespace Monitor.AF.Chat.Models;

public enum ChatRole { User, Agent }

public sealed record ChatMessage(ChatRole Role, string Content, DateTimeOffset CreatedAt);

public sealed record AgentResponse(ChatMessage Message, RemediationProposal? Proposal = null);

public sealed record RemediationProposal(
    string Id,
    string Title,
    string Summary,
    int Confidence,
    IReadOnlyList<string> Steps,
    string ExpectedImpact)
{
    public static RemediationProposal Demo { get; } = new(
        "rem-2048",
        "Recycle unhealthy replicas",
        "Restart the two replicas holding stale database connections, one at a time, while preserving capacity.",
        94,
        ["Drain replica traffic before restart", "Keep at least three healthy replicas", "Verify latency and error rate for five minutes"],
        "No expected downtime · approximately 3 minutes");
}
