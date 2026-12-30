// Ders 2.12: toplantı odası tool'larını HTTP üzerinden sunan MCP sunucusu. Ayrı bir uygulamadır ve model çağırmaz.

using L2_12_BuildMcpServer.McpServer;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddSingleton<RoomBookings>();

// WithTools, sınıftaki [McpServerTool] ile işaretli metotları sunar.
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<RoomTools>();

var app = builder.Build();
app.MapDefaultEndpoints();

// Client'ların bağlandığı adres.
app.MapMcp("/mcp");

await app.RunAsync();
