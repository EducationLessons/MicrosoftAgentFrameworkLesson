using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace Part2.AgentFramework.Api.Shared;

internal static class ChatClientExtensions
{
    public static void AddOpenRouterChatClient(this WebApplicationBuilder builder)
    {
        string apiKey = builder.Configuration["OpenRouter:ApiKey"]
            ?? throw new InvalidOperationException("OpenRouter:ApiKey is missing. Start the app through the AppHost.");
        string model = builder.Configuration["OpenRouter:Model"]
            ?? throw new InvalidOperationException("OpenRouter:Model is missing.");

        var openRouterClient = new OpenAIClient(
            new ApiKeyCredential(apiKey),
            new OpenAIClientOptions { Endpoint = new Uri("https://openrouter.ai/api/v1") });

        // For lessons that choose their own model.
        builder.Services.AddSingleton(openRouterClient);

        // ServiceDefaults already exports traces from the source named after the application.
        builder.Services.AddChatClient(openRouterClient.GetChatClient(model).AsIChatClient())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
