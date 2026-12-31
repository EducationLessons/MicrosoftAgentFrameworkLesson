// MCP adresine gelen her istekte Authorization header'ındaki anahtarı kontrol eder.

using System.Security.Cryptography;
using System.Text;

namespace L2_43_McpBeyondTools.McpServer;

internal static class ApiKeyCheck
{
    // Bu, paylaşılan tek bir anahtardır; OAuth değildir. Sunucu kimin çağırdığını bilmez, yalnızca anahtarı bilenleri içeri alır.
    public static void UseApiKeyFor(this WebApplication app, string path)
    {
        string apiKey = app.Configuration["Mcp:ApiKey"]
            ?? throw new InvalidOperationException("Mcp:ApiKey eksik. Uygulamayı AppHost üzerinden başlatın.");
        byte[] expected = Encoding.UTF8.GetBytes($"Bearer {apiKey}");

        app.Use(async (context, next) =>
        {
            byte[] sent = Encoding.UTF8.GetBytes(context.Request.Headers.Authorization.ToString());

            // FixedTimeEquals, karşılaştırma süresinden anahtarın tahmin edilmesini önler.
            if (context.Request.Path.StartsWithSegments(path) && !CryptographicOperations.FixedTimeEquals(sent, expected))
            {
                // Header yoksa ya da anahtar yanlışsa istek MCP'ye hiç ulaşmaz.
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = "Bearer";
                return;
            }

            await next(context);
        });
    }
}
