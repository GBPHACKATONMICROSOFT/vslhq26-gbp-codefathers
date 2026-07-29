using Azure.AI.Extensions.OpenAI;
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using OpenAI.Responses;

namespace Monitor.AF.Services;

#pragma warning disable OPENAI001

public interface IFoundryAgentClient
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default);
}

public sealed class FoundryAgentClient : IFoundryAgentClient
{
    private readonly ProjectResponsesClient _responsesClient;

    public FoundryAgentClient(IConfiguration configuration)
    {
        var endpoint = configuration["Foundry:ProjectEndpoint"]
            ?? configuration["FOUNDRY_PROJECT_ENDPOINT"]
            ?? throw new InvalidOperationException("Foundry project endpoint is not configured.");

        var agentName = configuration["Foundry:AgentName"]
            ?? configuration["FOUNDRY_AGENT_NAME"]
            ?? throw new InvalidOperationException("Foundry agent name is not configured.");

        var agentVersion = configuration["Foundry:AgentVersion"]
            ?? configuration["FOUNDRY_AGENT_VERSION"]
            ?? "2";

        var projectClient = new AIProjectClient(new Uri(endpoint), new DefaultAzureCredential());
        var agentReference = new AgentReference(agentName, agentVersion);

        _responsesClient = projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentReference);
    }

    public Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        ResponseResult response = _responsesClient.CreateResponse(prompt, cancellationToken: cancellationToken);
        return Task.FromResult(response.GetOutputText());
    }
}
