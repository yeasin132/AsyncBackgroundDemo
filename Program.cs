using AsyncBackgroundDemo.Services;
using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ✅ Add Hangfire (in-memory for demo)
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();

// ✅ Register Services
builder.Services.AddSingleton<LongRunningService>();
builder.Services.AddHostedService<SampleBackgroundJob>();

var app = builder.Build();

// ✅ Enable Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");

app.MapGet("/", async (LongRunningService service) =>
{
    await service.ProcessLargeFileAsync();
    return Results.Ok("Async process completed!");
});

app.Run();
