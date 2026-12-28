// OpenRouter'ın Responses API'si için ayrı bir chat client kaydeder.

// OpenAI kütüphanesindeki Responses API sınıfları deneyseldir, bu yüzden derleyici OPENAI001 hatasıyla build'i durdurur.
// Bu sınıfları yalnızca bu dosya kullanır ve OPENAI001'i yalnızca bu dosya kapatır.
#pragma warning disable OPENAI001

using Microsoft.Extensions.AI;
using OpenAI;

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class ResponsesChatClient
{
    public const string Key = "responses";

    // Aynı OpenRouter hesabı ve modeli, ama başka bir API: Chat Completions yerine Responses.
    public static void Add(WebApplicationBuilder builder)
    {
        string? model = builder.Configuration["OpenRouter:Model"];

        builder.Services.AddKeyedChatClient(Key, services =>
                services.GetRequiredService<OpenAIClient>().GetResponsesClient().AsIChatClient(model))
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
