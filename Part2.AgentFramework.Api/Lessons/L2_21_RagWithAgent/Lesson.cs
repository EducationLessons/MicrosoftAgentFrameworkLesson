// Ders 2.21 (Agent'a RAG ekleme): embedding üreticisini ve aramayı kaydeder, dersin endpoint'lerini /2-21 altında toplar.

using Microsoft.Extensions.AI;
using OpenAI;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public static class Lesson
{
    public static void AddLesson221(this WebApplicationBuilder builder)
    {
        // Bölüm 1'deki embedding üreticisinin aynısı. ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
        builder.Services.AddKeyedEmbeddingGenerator("embeddings", provider => provider.GetRequiredService<OpenAIClient>()
                .GetEmbeddingClient("openai/text-embedding-3-small")
                .AsIEmbeddingGenerator())
            .UseOpenTelemetry(sourceName: builder.Environment.ApplicationName);

        builder.Services.AddSingleton<CampsiteSearch>();
    }

    public static void MapLesson221(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-21");

        SearchBeforeEveryRun.Map(lesson);
        SearchAsTool.Map(lesson);
        AnswerWithSources.Map(lesson);
        WhenNothingFits.Map(lesson);
    }
}
