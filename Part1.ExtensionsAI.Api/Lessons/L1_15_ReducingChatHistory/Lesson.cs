// Ders 1.15 (Sohbet geçmişini kısaltma): reducer'ları kaydeder ve dersin endpoint'lerini /1-15 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class Lesson
{
    public static void AddLesson115(this WebApplicationBuilder builder)
    {
        ChatReducers.Add(builder.Services);
    }

    public static void MapLesson115(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-15");

        FullHistory.Map(lesson);
        DropOldMessages.Map(lesson);
        SummarizeOldMessages.Map(lesson);
        SeveralTurns.Map(lesson);
    }
}
