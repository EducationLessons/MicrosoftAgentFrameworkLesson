// Ders 2.15: ekibin skill'lerini HTTP üzerinden sunan MCP sunucusu. Ayrı bir uygulamadır ve model çağırmaz.

// MCP SDK'sının skill desteği deneyseldir ve sonraki sürümlerde değişebilir.
#pragma warning disable MCPEXP005

using ModelContextProtocol.Extensions.Skills;
using ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// "Skills" içinde SKILL.md bulunan her alt klasör bir skill olur. Dosyalar yalnızca başlangıçta okunur.
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithSkillsFromSubdirectories(Path.Combine(AppContext.BaseDirectory, "Skills"));

var app = builder.Build();
app.MapDefaultEndpoints();

// Client'ların bağlandığı adres.
app.MapMcp("/mcp");

await app.RunAsync();
