// Yalnızca bu dersin kullandığı chat client: OpenRouter'ın Responses API'si ve MCP sunucusunu kendisi çağırabilen bir model.

// OpenAI kütüphanesindeki Responses API sınıfları deneyseldir, bu yüzden derleyici OPENAI001 ile derlemeyi durdurur.
// Bu sınıfları bu derste yalnızca bu dosya kullanır, OPENAI001 de yalnızca burada kapatılır.
#pragma warning disable OPENAI001

using Microsoft.Extensions.AI;
using OpenAI;

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static class HostedMcpChatClient
{
    public const string Key = "hosted-mcp";

    // Kursun varsayılan modeli burada çalışmaz: OpenRouter üzerinden OpenAI, MCP isteğini 400 ile reddeder. xAI kabul eder.
    private const string Model = "x-ai/grok-4.3";

    public static void Add(WebApplicationBuilder builder)
    {
        builder.Services.AddKeyedChatClient(Key, services =>
                services.GetRequiredService<OpenAIClient>().GetResponsesClient().AsIChatClient(Model))
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
