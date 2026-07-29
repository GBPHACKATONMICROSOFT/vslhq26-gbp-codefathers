using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Monitor.AF.Services;

namespace Monitor.AF;

public class Function1
{
    private readonly ILogger<Function1> _logger;
    private readonly IFoundryAgentClient _foundryAgentClient;

    public Function1(ILogger<Function1> logger, IFoundryAgentClient foundryAgentClient)
    {
        _logger = logger;
        _foundryAgentClient = foundryAgentClient;
    }

    [Function("Function1")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        // Read body (if present) and prefer it over query string 'prompt'.
        string body = string.Empty;
        if (req.ContentLength.HasValue && req.ContentLength.Value > 0)
        {
            using var reader = new StreamReader(req.Body);
            body = await reader.ReadToEndAsync();
        }

        var promptFromQuery = req.Query["prompt"].ToString();

        // Choose body if present, otherwise query parameter, otherwise fallback to a default prompt.
        var prompt = !string.IsNullOrWhiteSpace(body) ? body : (!string.IsNullOrWhiteSpace(promptFromQuery) ? promptFromQuery : "Hello! Tell me a joke.");

        // If the incoming content looks like JSON, optionally wrap it with a short instruction so the agent knows how to handle it.
        if (!string.IsNullOrWhiteSpace(body))
        {
            // simple check for JSON-like payload
            var trimmed = body.TrimStart();
            if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
            {
                prompt = $"Handle the following JSON payload:\n{body}";
            }
        }

        var response = await _foundryAgentClient.AskAsync(prompt);
        return new OkObjectResult(response);
    }
}