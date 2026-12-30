// Ders 2.34 (Sıralı ve eşzamanlı orchestration): dersin endpoint'lerini /2-34 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class Lesson
{
    public static void MapLesson234(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-34");

        Sequential.Map(lesson);
        Concurrent.Map(lesson);
        OwnAggregator.Map(lesson);
        OneAgentWrites.Map(lesson);
        OneAgentReviews.Map(lesson);
    }
}
