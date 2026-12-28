using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Part2.AgentFramework.Api.Shared;

internal static class ChatClientExtensions
{
    public static void AddOpenRouterChatClient(this WebApplicationBuilder builder)
    {
        string apiKey = builder.Configuration["OpenRouter:ApiKey"]
            ?? throw new InvalidOperationException("OpenRouter:ApiKey eksik. Uygulamayı AppHost üzerinden başlatın.");
        string model = builder.Configuration["OpenRouter:Model"]
            ?? throw new InvalidOperationException("OpenRouter:Model eksik.");
        string endpoint = builder.Configuration["OpenRouter:Endpoint"]
            ?? throw new InvalidOperationException("OpenRouter:Endpoint eksik.");

        var openRouterClient = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(endpoint) });

        // Kendi modelini seçen dersler için.
        builder.Services.AddSingleton(openRouterClient);

        // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
        builder.Services.AddChatClient(openRouterClient.GetChatClient(model).AsIChatClient())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
