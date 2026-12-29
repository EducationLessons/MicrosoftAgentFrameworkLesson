// Ders 1.20 (RAG uygulaması): belge collection'ını kaydeder ve dersin endpoint'lerini /1-20 altında toplar.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_RagApplication;

public static class Lesson
{
    public static void AddLesson120(this WebApplicationBuilder builder)
    {
        // Ders 1.16, Qdrant store'u embedding üreticimizle birlikte kaydeder. Bu ders yalnızca kendi collection'ını ekler.
        builder.Services.AddSingleton(provider => provider.GetRequiredService<VectorStore>().GetCollection<ulong, GymDocument>("gym-documents"));
    }

    public static void MapLesson120(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-20");

        IndexDocuments.Map(lesson);
        AskWithoutDocuments.Map(lesson);
        FindDocuments.Map(lesson);
        AskWithDocuments.Map(lesson);
    }
}
