// Ders 1.21 (RAG uygulaması): belge collection'ını kaydeder ve dersin endpoint'lerini /1-21 altında toplar.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class Lesson
{
    public static void AddLesson121(this WebApplicationBuilder builder)
    {
        // Ders 1.17, Qdrant store'u embedding üreticimizle birlikte kaydeder. Bu ders yalnızca kendi collection'ını ekler.
        builder.Services.AddSingleton(provider => provider.GetRequiredService<VectorStore>().GetCollection<ulong, GymDocument>("gym-documents"));
    }

    public static void MapLesson121(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-21");

        IndexDocuments.Map(lesson);
        AskWithoutDocuments.Map(lesson);
        FindDocuments.Map(lesson);
        AskWithDocuments.Map(lesson);
    }
}
