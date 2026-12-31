using AppHost;

var builder = DistributedApplication.CreateBuilder(args);

// Ders 3.10: "aspire publish" ve "aspire deploy" yalnızca o dersin (ya da ders 3.12'nin) container'larını üretir. Normal çalıştırma buraya girmez.
if (builder.ExecutionContext.IsPublishMode)
{
    // Ders 3.12: "-- --target kubernetes" ya da "-- --target container-apps". Hedef verilmezse ders 3.10'un modeli üretilir.
    if (!builder.AddLesson312Target())
    {
        builder.AddLesson310Containers();
    }

    await builder.Build().RunAsync();
    return;
}

var openRouterKey = builder.AddParameterFromConfiguration("openrouter-api-key", "OPENROUTER_API_KEY", secret: true);

// Ders 1.13'ün Redis örneği (05), ders 2.18 ve 3.10 için, Docker gerektirir. AppHost ile birlikte başlar; diğer dersler bu olmadan çalışır.
// Persistent: AppHost kapanınca container silinmez. Sonraki çalıştırmada Aspire var olan container'ı kullanır.
var cache = builder.AddRedis("cache")
    .WithLifetime(ContainerLifetime.Persistent);

// Qdrant ders 1.16 ve sonrası, SQL Server ders 1.15 (10, 11) ve 1.16 için. Bu iki veritabanı da Docker gerektirir ve aynı şekilde dashboard'dan başlatılır.
var qdrant = builder.AddQdrant("qdrant")
    .WithExplicitStart();

// Vector türü SQL Server 2025 gerektirir. Aspire varsayılan olarak 2022 imajını kullanır.
var sqlServer = builder.AddSqlServer("sql-server")
    .WithImageTag("2025-latest")
    .WithExplicitStart();
var helpCenter = sqlServer.AddDatabase("help-center");
var library = sqlServer.AddDatabase("library");

// Yalnızca ders 1.17 için. Resmî imajda full-text search yoktur, bu yüzden Aspire bunu içeren bir imaj oluşturur.
var support = builder.AddSqlServer("sql-server-full-text")
    .WithDockerfile("../Part1.ExtensionsAI.Api/Lessons/L1_17_HybridSearch/SqlServer")
    .WithExplicitStart()
    .AddDatabase("support");

builder.AddDotnetProject("part1-extensions-ai", "../Part1.ExtensionsAI.Api/Part1.ExtensionsAI.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithReference(cache)
    .WithReference(qdrant)
    .WithReference(helpCenter)
    .WithReference(library)
    .WithReference(support)
    .WithHttpHealthCheck("/health");

// Yalnızca ders 2.12 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
var roomsMcpServer = builder.AddDotnetProject("rooms-mcp-server", "../L2_12_BuildMcpServer.McpServer/L2_12_BuildMcpServer.McpServer.csproj")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

// Yalnızca ders 2.15 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
var skillsMcpServer = builder.AddDotnetProject("skills-mcp-server", "../L2_15_SkillsFromMcp.McpServer/L2_15_SkillsFromMcp.McpServer.csproj")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

// Yalnızca ders 2.25 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
var governedMcpServer = builder.AddDotnetProject("governed-mcp-server", "../L2_25_GoverningMcpCalls.McpServer/L2_25_GoverningMcpCalls.McpServer.csproj")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

// Yalnızca ders 2.43 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
// Anahtar ilk çalıştırmada üretilir ve user secrets'ta saklanır; kodda ya da ayar dosyasında yer almaz.
var bookingMcpKey = builder.AddParameter("booking-mcp-key", new GenerateParameterDefault { MinLength = 32, Special = false }, secret: true, persist: true);
var bookingMcpServer = builder.AddDotnetProject("booking-mcp-server", "../L2_43_McpBeyondTools.McpServer/L2_43_McpBeyondTools.McpServer.csproj")
    .WithEnvironment("Mcp__ApiKey", bookingMcpKey)
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

// Yalnızca ders 2.45 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
var scheduleMcpServer = builder.AddDotnetProject("schedule-mcp-server", "../L2_45_McpApps.McpServer/L2_45_McpApps.McpServer.csproj")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

// Yalnızca ders 2.37 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
var legalAgent = builder.AddDotnetProject("legal-agent", "../L2_37_CallingRemoteAgentsA2A.RemoteAgent/L2_37_CallingRemoteAgentsA2A.RemoteAgent.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();
// Agent card, diğer uygulamaların ulaşabileceği adresi içermelidir.
legalAgent.WithEnvironment("PublicUrl", legalAgent.GetEndpoint("http"));

// Yalnızca ders 2.49 için, Docker gerektirir. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
// Community sürümüdür, lisans anahtarı gerekmez. Volume yok: container silinince graph da silinir, ders onu bir endpoint ile yeniden yükler.
var graphPassword = builder.AddParameter("neo4j-password", new GenerateParameterDefault { MinLength = 32, Special = false }, secret: true);
var graphDatabase = builder.AddContainer("neo4j", "neo4j", "2026.11.0-community")
    .WithEnvironment("NEO4J_AUTH", ReferenceExpression.Create($"neo4j/{graphPassword}"))
    .WithEndpoint(targetPort: 7687, name: "bolt", scheme: "bolt")
    .WithHttpEndpoint(targetPort: 7474, name: "browser")
    .WithHttpHealthCheck("/", endpointName: "browser")
    .WithExplicitStart();

builder.AddDotnetProject("part2-agent-framework", "../Part2.AgentFramework.Api/Part2.AgentFramework.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithEnvironment("Neo4j__Uri", graphDatabase.GetEndpoint("bolt"))
    .WithEnvironment("Neo4j__Password", graphPassword)
    .WithReference(roomsMcpServer)
    .WithReference(skillsMcpServer)
    .WithReference(governedMcpServer)
    .WithReference(bookingMcpServer)
    .WithEnvironment("BookingMcp__ApiKey", bookingMcpKey)
    .WithReference(scheduleMcpServer)
    .WithReference(legalAgent)
    .WithReference(cache)
    .WithHttpHealthCheck("/health");

// Yalnızca ders 3.9 için, Docker gerektirir. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır.
// Emulator her şeyi bellekte tutar: bu kaynak durunca konuşmalar ve işler silinir.
var scheduler = builder.AddContainer("durable-task-scheduler", "mcr.microsoft.com/dts/dts-emulator", "latest")
    .WithHttpEndpoint(targetPort: 8080, name: "grpc")
    .WithHttpEndpoint(targetPort: 8082, name: "dashboard")
    .WithExplicitStart();

// Yalnızca ders 3.11 için. Dashboard'dan başlatılır; diğer dersler bu olmadan çalışır. Foundry'deki gibi, portu PORT değişkeninden okur.
var hostedAgent = builder.AddDotnetProject("hosted-agent", "../L3_11_FoundryHostedAgents.HostedAgent/L3_11_FoundryHostedAgents.HostedAgent.csproj")
    .WithHttpEndpoint(port: 5311, env: "PORT")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithHttpHealthCheck("/readiness")
    .WithExplicitStart();

var part3 = builder.AddDotnetProject("part3-publish", "../Part3.Publish.Api/Part3.Publish.Api.csproj")
    .WithEnvironment("OpenRouter__ApiKey", openRouterKey)
    .WithEnvironment("ConnectionStrings__durable-task-scheduler",
        ReferenceExpression.Create($"Endpoint={scheduler.GetEndpoint("grpc")};TaskHub=default;Authentication=None"))
    .WithReference(cache)
    .WithEnvironment("HostedAgent__Url", hostedAgent.GetEndpoint("http"))
    .WithHttpHealthCheck("/health");
// Ders 3.5'in agent card'ları, diğer uygulamaların ulaşabileceği adresi içermelidir.
part3.WithEnvironment("PublicUrl", part3.GetEndpoint("http"));

await builder.Build().RunAsync();
