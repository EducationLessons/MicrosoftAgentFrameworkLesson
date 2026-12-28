var builder = DistributedApplication.CreateBuilder(args);

var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

// Yalnızca ders 1.14 için, Docker gerektirir. Dashboard'dan başlatın; diğer dersler bu olmadan çalışır.
var cache = builder.AddRedis("cache")
    .WithExplicitStart();

// Ders 1.17 ve sonrası için. Bu iki veritabanı da Docker gerektirir ve aynı şekilde dashboard'dan başlatılır.
var qdrant = builder.AddQdrant("qdrant")
    .WithExplicitStart();

// Vector türü SQL Server 2025 gerektirir. Aspire varsayılan olarak 2022 imajını kullanır.
var sqlServer = builder.AddSqlServer("sql-server")
    .WithImageTag("2025-latest")
    .WithExplicitStart();
var library = sqlServer.AddDatabase("library");

// Yalnızca ders 1.18 için. Resmî imajda full-text search yoktur, bu yüzden Aspire bunu içeren bir imaj oluşturur.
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
