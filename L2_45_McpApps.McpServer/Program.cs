// Ders 2.45: bir tool'u ve o tool'un sonucunu gösteren HTML sayfasını sunan MCP sunucusu. Ayrı bir uygulamadır ve model çağırmaz.

// MCP Apps deneyseldir; bu satır olmadan derleme MCPEXP003 hatasıyla durur.
#pragma warning disable MCPEXP003

using L2_45_McpApps.McpServer;
using ModelContextProtocol.Extensions.Apps;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddSingleton<RoomSchedules>();

// WithMcpApps, [McpAppUi] ile işaretli tool'ların "_meta.ui" alanını doldurur. Tool'lar kaydedildikten sonra çağrılır.
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<ScheduleTools>()
    .WithResources<ScheduleUi>()
    .WithMcpApps();

var app = builder.Build();
app.MapDefaultEndpoints();

// Client'ların bağlandığı adres.
app.MapMcp("/mcp");

await app.RunAsync();
