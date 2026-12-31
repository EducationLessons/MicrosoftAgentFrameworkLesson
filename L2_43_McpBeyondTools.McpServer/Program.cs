// Ders 2.43: tool'ların yanında resource, prompt ve elicitation sunan, anahtarla korunan MCP sunucusu. Ayrı bir uygulamadır ve model çağırmaz.

using L2_43_McpBeyondTools.McpServer;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddSingleton<Rooms>();

// Her With... satırı, sunucunun client'lara sunduğu bir özellik türünü ekler.
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithResources<RoomResources>()
    .WithPrompts<RoomPrompts>()
    .WithTools<BookingTools>();

var app = builder.Build();
app.MapDefaultEndpoints();

// Anahtarı göndermeyen istekler 401 alır. /health adresi açık kalır.
app.UseApiKeyFor("/mcp");

// Client'ların bağlandığı adres.
app.MapMcp("/mcp");

await app.RunAsync();
