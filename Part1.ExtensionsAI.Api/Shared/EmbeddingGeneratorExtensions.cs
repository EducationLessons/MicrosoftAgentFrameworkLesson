using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Shared;

internal static class EmbeddingGeneratorExtensions
{
    // Bunu, OpenAIClient'ı kaydeden AddOpenRouterChatClient'tan sonra çağırın.
    public static void AddOpenRouterEmbeddingGenerator(this WebApplicationBuilder builder)
    {
        // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
        builder.Services.AddKeyedEmbeddingGenerator("embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);
    }
}
