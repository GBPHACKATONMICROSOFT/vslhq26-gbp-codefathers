# vslhq26-gbp-codefathers

# Monitor.AF

An AI-assisted monitoring workflow that accepts operational prompts or incident payloads, sends them to an Azure AI Foundry agent, and can be extended with MCP tools for data lookup and notification workflows.

## Team

- Mohammad Shahrasbi (mshahrasbi)
- Joel Rodriguez (octopadainc)
- Kevin Overly (overlyk)

## Category

- **Primary:** AI agent/workflow automation
- **Secondary:** Copilot integration

## What it does

Monitor.AF is a multi-project prototype for handling monitoring and incident-response scenarios with AI. The Azure Functions app exposes an HTTP endpoint that accepts either free-form prompts or JSON payloads and forwards them to an Azure AI Foundry agent for analysis. Alongside that, the solution includes MCP servers for read-only SQL access and future email actions so a Copilot-driven workflow can look up operational data and trigger follow-up steps.

## Architecture

The current solution is split into three main processes:

- **Monitor.AF**: an HTTP-triggered Azure Functions app that receives requests and calls an Azure AI Foundry agent.
- **MCP.SqlServer**: a stdio-based MCP server that runs read-only `SELECT`/`WITH` queries against a configured SQL Server database.
- **MCP.EmailServer**: a stdio-based MCP server project intended for notification actions; it currently still runs the sample random-number MCP tool and includes a placeholder email tool implementation.

```text
Monitoring system / client
		  |
		  v
  Azure Function (Monitor.AF)
		  |
		  v
 Azure AI Foundry agent

Copilot / MCP host
   |                \
   v                 v
MCP.SqlServer    MCP.EmailServer
   |                 |
   v                 v
SQL Server       Email action scaffold
```

## Tech stack

- **Languages:** C#
- **Frameworks/libraries:** .NET 10, Azure Functions isolated worker, Model Context Protocol C# SDK, Microsoft.Data.SqlClient, Azure Monitor OpenTelemetry exporter
- **AI models/services:** Azure AI Foundry agent via `Azure.AI.Projects` and `Azure.AI.Extensions.OpenAI`
- **Hosting:** Azure Functions for the HTTP endpoint; local/self-hosted stdio MCP servers for tooling

## Getting started

### Prerequisites

- .NET 10 SDK
- Azure Functions Core Tools v4 or Visual Studio 2026 for running the function app locally
- An Azure AI Foundry project and deployed agent
- Azure sign-in available to `DefaultAzureCredential`
- A SQL Server instance if you want to use the SQL MCP server
- Local storage emulator or Azure Storage connection for `AzureWebJobsStorage`

Required configuration values:

- `FOUNDRY_PROJECT_ENDPOINT`: full Azure AI Foundry project endpoint URL, for example `https://<resource>.services.ai.azure.com/api/projects/<project>`
- `FOUNDRY_AGENT_NAME`: Foundry agent name string
- `FOUNDRY_AGENT_VERSION`: Foundry agent version string or number
- `AZURE_TENANT_ID`: Azure tenant GUID used by local authentication
- `APPLICATIONINSIGHTS_CONNECTION_STRING` (optional): Azure Monitor/Application Insights connection string
- `ConnectionStrings__SqlServer`: SQL Server ADO.NET connection string for the MCP SQL server
- `AzureWebJobsStorage`: Azure Functions storage connection string, typically Azurite for local development

### Setup

```sh
# Clone the repo
git clone https://github.com/GBPHACKATONMICROSOFT/vslhq26-gbp-codefathers.git
cd vslhq26-gbp-codefathers/Monitor.AF

# Install dependencies
dotnet restore Monitor.AF.slnx

# Configure local settings for the Azure Function
# - set AzureWebJobsStorage
# - set FOUNDRY_PROJECT_ENDPOINT
# - set FOUNDRY_AGENT_NAME
# - set FOUNDRY_AGENT_VERSION
# - set AZURE_TENANT_ID

# Configure SQL access for the MCP server
# - set ConnectionStrings__SqlServer

# Run the Azure Function app
# (use Visual Studio or Azure Functions Core Tools)

# Run the SQL MCP server
dotnet run --project MCP.SqlServer/MCP.SqlServer.csproj

# Run the email MCP server
dotnet run --project MCP.EmailServer/MCP.EmailServer.csproj
```

### Configuration

This repo currently uses project-specific configuration files plus environment variables rather than a committed `.env.example` file.

- `Monitor.AF/local.settings.json`: local Azure Functions settings for `AzureWebJobsStorage` and the Foundry-related values
- Environment variables or local configuration for:
  - `FOUNDRY_PROJECT_ENDPOINT`
  - `FOUNDRY_AGENT_NAME`
  - `FOUNDRY_AGENT_VERSION`
  - `AZURE_TENANT_ID`
  - `APPLICATIONINSIGHTS_CONNECTION_STRING` (optional)
  - `ConnectionStrings__SqlServer`

## Demo Video

- https://youtu.be/s_k5ctuKV5o

## Known limitations

- The Azure Function currently forwards prompts to the Foundry agent, but the broader end-to-end workflow between the function and MCP servers is not wired together inside this repo.
- `MCP.EmailServer` still registers the sample `RandomNumberTools` in `Program.cs`; the `send_email` tool exists only as a scaffold and does not call a real mail provider yet.
- The SQL MCP server intentionally supports only read-only `SELECT` and `WITH` queries.
- Team details, demo assets, and deployment information still need to be filled in.

## License

MIT
