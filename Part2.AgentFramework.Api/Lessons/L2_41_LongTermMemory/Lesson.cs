// Ders 2.41 (Session'lar arası uzun süreli bellek): embedding üreticisini ve vector store'u kaydeder, dersin endpoint'lerini /2-41 altında toplar.

using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using OpenAI;

namespace Part2.AgentFramework.Api.Lessons.L2_41_LongTermMemory;

public static class Lesson
{
    public static void AddLesson241(this WebApplicationBuilder builder)
    {
        // Bölüm 1'deki embedding üreticisinin aynısı. ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
        builder.Services.AddKeyedEmbeddingGenerator("memory-embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

        // Tek bir store tüm isteklere hizmet eder, bu yüzden bir session'ın yazdığını sonraki session bulur.
        // Bellekte durur: API durduğunda silinir. Store, vektörleri bizim üreticimizle kendisi oluşturur.
        builder.Services.AddKeyedSingleton<VectorStore>("memory", (provider, _) => new InMemoryVectorStore(new InMemoryVectorStoreOptions
        {
            EmbeddingGenerator = provider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("memory-embeddings")
        }));
    }

    public static void MapLesson241(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-41");

        RememberAcrossSessions.Map(lesson);
        StorageAndSearchScope.Map(lesson);
        SearchOnDemand.Map(lesson);
        MaxResults.Map(lesson);
    }
}
