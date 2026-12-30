// Ders 2.20 (Uzun konuşmalar için compaction): dersin endpoint'lerini /2-20 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

public static class Lesson
{
    public static void MapLesson220(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-20");

        WithoutCompaction.Map(lesson);
        SlidingWindow.Map(lesson);
        SummarizeOldTurns.Map(lesson);
    }
}
