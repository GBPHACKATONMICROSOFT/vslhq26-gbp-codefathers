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

        var prompt = req.Query["prompt"].ToString();
        if (string.IsNullOrWhiteSpace(prompt))
        {
            prompt = "Hello! Tell me a joke.";
        }

        var response = await _foundryAgentClient.AskAsync(prompt);
        return new OkObjectResult(response);
    }
}