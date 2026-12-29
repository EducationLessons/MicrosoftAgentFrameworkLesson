// Ders 1.6 (ChatOptions): varsayılan seçenekli istemciyi kaydeder ve dersin endpoint'lerini /1-06 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class Lesson
{
    public static void AddLesson106(this WebApplicationBuilder builder)
    {
        DefaultOptions.AddClient(builder.Services);
    }

    public static void MapLesson106(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-06");

        InstructionsAndModel.Map(lesson);
        OutputLimit.Map(lesson);
        ReasoningEffortLevel.Map(lesson);
        StopSequences.Map(lesson);
        DefaultOptions.Map(lesson);
    }
}
