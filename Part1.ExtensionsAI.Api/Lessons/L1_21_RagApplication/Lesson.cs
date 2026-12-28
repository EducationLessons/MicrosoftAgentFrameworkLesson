using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class Lesson
{
    public static void AddLesson121(this WebApplicationBuilder builder)
    {
        // Lesson 1.17 registers the Qdrant store with our embedding generator. This lesson only adds its own collection.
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
