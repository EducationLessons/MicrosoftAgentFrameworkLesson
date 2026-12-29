// Ders 1.16 (Embedding'ler ve anlamsal arama): üreticileri ve index'i kaydeder, endpoint'leri /1-16 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class Lesson
{
    public static void AddLesson116(this WebApplicationBuilder builder)
    {
        // Normal üretici olan "embeddings", Shared içindedir. Cache ve token sayacı onun etrafındaki katmanlardır.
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
        SimilarityTable.Map(lesson);
    }
}
