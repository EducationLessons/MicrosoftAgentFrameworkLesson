var builder = DistributedApplication.CreateBuilder(args);

var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

// Lesson 1.14 only, and it needs Docker. Start it in the dashboard; the other lessons run without it.
var cache = builder.AddRedis("cache")
    .WithExplicitStart();

// Lesson 1.17 and later. The two databases also need Docker, and they start in the dashboard in the same way.
var qdrant = builder.AddQdrant("qdrant")
    .WithExplicitStart();

// The vector type needs SQL Server 2025. Aspire uses the 2022 image by default.
var sqlServer = builder.AddSqlServer("sql-server")
    .WithImageTag("2025-latest")
    .WithExplicitStart();
var library = sqlServer.AddDatabase("library");

// Lesson 1.18 only. The official image has no full-text search, so Aspire builds an image that has it.
var support = builder.AddSqlServer("sql-server-full-text")
    .WithDockerfile("../Part1.ExtensionsAI.Api/Lessons/L1_18_HybridSearch/SqlServer")
    .WithExplicitStart()
    .AddDatabase("support");

builder.AddDotnetProject("part1-extensions-ai", "../Part1.ExtensionsAI.Api/Part1.ExtensionsAI.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithReference(cache)
    .WithReference(qdrant)
    .WithReference(library)
    .WithReference(support)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part2-agent-framework", "../Part2.AgentFramework.Api/Part2.AgentFramework.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("part3-publish", "../Part3.Publish.Api/Part3.Publish.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health");

await builder.Build().RunAsync();
