// Background response destekleyen client'ı kaydeder ve onu kullanan agent'ı oluşturur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

internal static class BackgroundAgent
{
    public const string ClientKey = "background-responses";

    public static void AddChatClient(WebApplicationBuilder builder)
    {
        // Background response destekleyen bir sağlayıcı için değişen tek satır.
        IChatClient client = new ScriptedBackgroundChatClient();

        builder.Services.AddKeyedChatClient(ClientKey, client)
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }

    public static AIAgent Create(IChatClient chatClient)
    {
        return chatClient
            .AsAIAgent(name: "DatabaseAdvisor", instructions: "Küçük mağazaların veritabanı seçmesine yardım ediyorsun. Birkaç cümleyle cevap ver.")
            .WithTelemetry();
    }
}
