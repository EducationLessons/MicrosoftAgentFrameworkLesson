var builder = DistributedApplication.CreateBuilder(args);

var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

// Lesson 1.14 only, and it needs Docker. Start it in the dashboard; the other lessons run without it.
var cache = builder.AddRedis("cache")
    .WithExplicitStart();

builder.AddDotnetProject("part1-extensions-ai", "../Part1.ExtensionsAI.Api/Part1.ExtensionsAI.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithReference(cache)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part2-agent-framework", "../Part2.AgentFramework.Api/Part2.AgentFramework.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part3-publish", "../Part3.Publish.Api/Part3.Publish.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
