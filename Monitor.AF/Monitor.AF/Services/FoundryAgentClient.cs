using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
using Azure.Identity;
using OpenAI.Responses;
using Microsoft.Extensions.Configuration;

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

        var tenantId = Environment.GetEnvironmentVariable("AZURE_TENANT_ID");

            var credential = new DefaultAzureCredential(
            new DefaultAzureCredentialOptions
            {
                VisualStudioTenantId = tenantId
            });

        AIProjectClient projectClient = new(endpoint: new Uri(endpoint), tokenProvider: credential);
        AgentReference agentReference = new(name: agentName, version: agentVersion);

        _responsesClient = projectClient.GetProjectOpenAIClient().GetProjectResponsesClientForAgent(agentReference);
    }

    public Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        ResponseResult response = _responsesClient.CreateResponse(prompt, cancellationToken: cancellationToken);
        return Task.FromResult(response.GetOutputText());
    }
}
