// Ders 1.15 (Embedding'ler ve anlamsal arama): üreticileri ve index'i kaydeder, endpoint'leri /1-15 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Basics;
using Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.InMemorySearch;
using Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Middleware;
using Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.SqlServer;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch;

public static class Lesson
{
    public static void AddLesson115(this WebApplicationBuilder builder)
    {
        // Normal üretici olan "embeddings", Shared içindedir. Cache ve token sayacı onun etrafındaki katmanlardır.
        CacheEmbeddings.AddGenerator(builder.Services);
        CountTokens.AddGenerator(builder.Services);

        builder.Services.AddSingleton<ArticleIndex>();

        // Health check yok: diğer örnekler bu veritabanı olmadan da çalışmalıdır.
        builder.AddSqlServerDbContext<HelpCenterContext>("help-center", settings => settings.DisableHealthChecks = true);
    }

    public static void MapLesson115(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-15");

        CreateEmbedding.Map(lesson);
        CompareTwoTexts.Map(lesson);
        FindClosestTexts.Map(lesson);
        CacheEmbeddings.Map(lesson);
        CountTokens.Map(lesson);
        IndexArticles.Map(lesson);
        SearchArticles.Map(lesson);
        CompareWithExactText.Map(lesson);
        SimilarityTable.Map(lesson);
        SaveArticlesToSqlServer.Map(lesson);
        SearchArticlesInSqlServer.Map(lesson);
    }
}
