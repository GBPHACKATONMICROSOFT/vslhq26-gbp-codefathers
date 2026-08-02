# Monitor.AF.Chat

Blazor Interactive Server UI for human collaboration during incident remediation.

## Included

- Incident context and live-signal sidebar
- Agent/user conversation workspace
- Remediation proposal with explicit approve/reject controls
- Responsive layout
- `IAgentChatService` boundary for connecting an Azure agent
 - `IAgentChatService` boundary for connecting an Azure agent
- Container definition for Azure Container Apps

## Add it to the existing repository

Copy this directory to:

```text
C:\HackatonApp\vslhq26-gbp-codefathers\Monitor.AF\Monitor.AF.Chat
```

In Visual Studio, use **Add > Existing Project** and select
`Monitor.AF.Chat.csproj`. If the repository uses a solution file, you can instead run:

```powershell
dotnet sln <solution-file> add Monitor.AF.Chat\Monitor.AF.Chat.csproj
```

Run locally:

```powershell
dotnet run --project Monitor.AF.Chat\Monitor.AF.Chat.csproj
```

## Connect the real agent

Create an implementation of `IAgentChatService` that calls the chosen Azure agent
SDK/API. Register your implementation in `Program.cs`, for example:

```csharp
builder.Services.AddScoped<IAgentChatService, MyAgentChatService>();
```

Keep credentials server-side through Azure Container Apps secrets or managed
identity. Do not expose agent or MCP credentials to the Blazor component.

`ApproveAsync` is intentionally separate from `SendAsync`. Preserve that separation
so a conversational response cannot silently authorize a state-changing remediation.
