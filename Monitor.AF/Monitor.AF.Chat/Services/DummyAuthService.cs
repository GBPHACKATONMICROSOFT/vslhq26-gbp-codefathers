using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Monitor.AF.Chat.Services;

public sealed class DummyAuthService : IAuthService
{
    private readonly string _validUser;
    private readonly string _validPassword;

    public DummyAuthService(IConfiguration configuration)
    {
        // Read credentials from configuration. Do not keep defaults in code.
        _validUser = configuration["Auth:ValidUser"] ?? throw new InvalidOperationException("Auth:ValidUser is not configured.");
        _validPassword = configuration["Auth:ValidPassword"] ?? throw new InvalidOperationException("Auth:ValidPassword is not configured.");
    }

    public bool IsAuthenticated { get; private set; }
    public string? UserName { get; private set; }

    public Task<bool> LoginAsync(string username, string password)
    {
        if (username == _validUser && password == _validPassword)
        {
            IsAuthenticated = true;
            UserName = username;
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task LogoutAsync()
    {
        IsAuthenticated = false;
        UserName = null;
        return Task.CompletedTask;
    }
}
