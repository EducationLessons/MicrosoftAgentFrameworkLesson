var builder = DistributedApplication.CreateBuilder(args);

var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

builder.AddDotnetProject("part1-extensions-ai", "../Part1.ExtensionsAI.Api/Part1.ExtensionsAI.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part2-agent-framework", "../Part2.AgentFramework.Api/Part2.AgentFramework.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part3-publish", "../Part3.Publish.Api/Part3.Publish.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
