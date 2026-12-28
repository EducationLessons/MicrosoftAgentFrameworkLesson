using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Shared;

internal static class EmbeddingGeneratorExtensions
{
    // Call this after AddOpenRouterChatClient, which registers the OpenAIClient.
    public static void AddOpenRouterEmbeddingGenerator(this WebApplicationBuilder builder)
    {
        // ServiceDefaults already exports traces from the source named after the application.
        builder.Services.AddKeyedEmbeddingGenerator("embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
