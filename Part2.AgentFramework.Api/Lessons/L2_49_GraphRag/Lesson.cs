// Ders 2.49 (Neo4j ile GraphRAG): Neo4j driver'ını ve embedding üreticisini kaydeder, dersin endpoint'lerini /2-49 altında toplar.

using Microsoft.Extensions.AI;
using Neo4j.Driver;
using OpenAI;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

public static class Lesson
{
    public static void AddLesson249(this WebApplicationBuilder builder)
    {
        // Ders 2.21'deki embedding üreticisinin aynısı, bu dersin kendi anahtarıyla.
        builder.Services.AddKeyedEmbeddingGenerator("graph-embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

        builder.Services.AddSingleton<CypherLog>();

        // Driver bağlantıları kendisi yönetir, uygulama için bir tane yeter. İlk sorguya kadar Neo4j'ye bağlanmaz,
        // bu yüzden diğer dersler Neo4j olmadan da çalışır.
        builder.Services.AddSingleton(provider =>
        {
            string uri = builder.Configuration["Neo4j:Uri"]
                ?? throw new InvalidOperationException("Neo4j:Uri eksik. Uygulamayı AppHost üzerinden başlatın.");
            string password = builder.Configuration["Neo4j:Password"]
                ?? throw new InvalidOperationException("Neo4j:Password eksik. Uygulamayı AppHost üzerinden başlatın.");

            // Neo4j çalışmıyorsa driver varsayılan olarak 60 saniye bekler. Burada 5 saniye sonra hata verir.
            return GraphDatabase.Driver(uri, AuthTokens.Basic("neo4j", password), config => config
                .WithLogger(provider.GetRequiredService<CypherLog>())
                .WithConnectionAcquisitionTimeout(TimeSpan.FromSeconds(5)));
        });
    }

    public static void MapLesson249(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-49");

        LoadGraph.Map(lesson);
        VectorSearchOnly.Map(lesson);
        FollowRelations.Map(lesson);
    }
}
