// Ders 2.25: tool çağrılarını policy.yaml dosyasındaki kurallara göre denetleyen MCP sunucusu. Ayrı bir uygulamadır ve model çağırmaz.

using AgentGovernance.Extensions.ModelContextProtocol;
using L2_25_GoverningMcpCalls.McpServer;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<RoomTools>()
    .WithGovernance(options =>
    {
        options.PolicyPaths.Add(Path.Combine(AppContext.BaseDirectory, "policy.yaml"));

        // Bu örnekte kimlik doğrulama yok. Varsayılan değer (true) ile her çağrı reddedilirdi.
        options.RequireAuthenticatedAgentId = false;
        options.DefaultAgentId = "did:mcp:room-assistant";

        // 5.0.0 sürümü varsayılan ayarla her çağrıyı iki kez değerlendirir. Bu ayar ikinci değerlendirmeyi kapatır.
        // WithTools ile eklenen tool'lar yine denetlenir.
        options.GovernFallbackHandlers = false;
    });

var app = builder.Build();
app.WriteDecisionsToLog();

// Tool açıklamaları, MCP ayarları ilk okunduğunda taranır. Ayarları burada okuyoruz ki şüpheli bir açıklama
// ilk istekte değil, uygulama başlarken hata versin.
_ = app.Services.GetRequiredService<IOptions<McpServerOptions>>().Value;

app.MapDefaultEndpoints();
app.MapMcp("/mcp");

await app.RunAsync();
