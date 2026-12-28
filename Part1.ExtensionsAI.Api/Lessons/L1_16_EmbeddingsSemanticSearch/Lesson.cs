using Microsoft.Extensions.AI;
using OpenAI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class Lesson
{
    public static void AddLesson116(this WebApplicationBuilder builder)
    {
        // The normal generator of this lesson. The cache and the token counter are layers around it.
        builder.Services.AddKeyedEmbeddingGenerator("embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

        CacheEmbeddings.AddGenerator(builder.Services);
        CountTokens.AddGenerator(builder.Services);

        builder.Services.AddSingleton<ArticleIndex>();
    }

    public static void MapLesson116(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-16");

        CreateEmbedding.Map(lesson);
        CompareTwoTexts.Map(lesson);
        FindClosestTexts.Map(lesson);
        CacheEmbeddings.Map(lesson);
        CountTokens.Map(lesson);
        IndexArticles.Map(lesson);
        SearchArticles.Map(lesson);
        CompareWithExactText.Map(lesson);
    }
}
