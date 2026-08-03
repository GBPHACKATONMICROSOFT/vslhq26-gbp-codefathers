using Monitor.AF.Chat.Components;
using Monitor.AF.Chat.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
// Use the FoundryAgentChatService to route chat to the configured Foundry agent.
// Register the Foundry client implementation and the chat service.
builder.Services.AddSingleton<IFoundryAgentClient, FoundryAgentClient>();
builder.Services.AddScoped<IAgentChatService, FoundryAgentChatService>();
builder.Services.AddScoped<IAuthService, DummyAuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
