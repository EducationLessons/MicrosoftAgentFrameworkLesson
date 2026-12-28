using CommunityToolkit.VectorData.Qdrant;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class Lesson
{
    public static void AddLesson117(this WebApplicationBuilder builder)
    {
        // No health checks: the other lessons must also run without these two databases.
        builder.AddQdrantClient("qdrant", settings => settings.DisableHealthChecks = true);
        builder.AddSqlServerDbContext<LibraryContext>("library", settings => settings.DisableHealthChecks = true);

        // The store creates the vectors itself, with our generator.
        builder.Services.AddQdrantVectorStore(optionsProvider: provider => new QdrantVectorStoreOptions
        {
            EmbeddingGenerator = provider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("embeddings")
        });
        builder.Services.AddSingleton(provider => provider.GetRequiredService<VectorStore>().GetCollection<ulong, BookRecord>("books"));
    }

    public static void MapLesson117(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-17");

        SaveToQdrant.Map(lesson);
        SearchInQdrant.Map(lesson);
        FilterInQdrant.Map(lesson);
        ChangeInQdrant.Map(lesson);
        SaveToSqlServer.Map(lesson);
        SearchInSqlServer.Map(lesson);
        VectorIndex.Map(lesson);
    }
}
