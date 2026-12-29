// Ders 1.14 (Sohbet geçmişini kısaltma): reducer'ları kaydeder ve dersin endpoint'lerini /1-14 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class Lesson
{
    public static void AddLesson114(this WebApplicationBuilder builder)
    {
        ChatReducers.Add(builder.Services);
    }

    public static void MapLesson114(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-14");

        FullHistory.Map(lesson);
        DropOldMessages.Map(lesson);
        SummarizeOldMessages.Map(lesson);
        SeveralTurns.Map(lesson);
    }
}
