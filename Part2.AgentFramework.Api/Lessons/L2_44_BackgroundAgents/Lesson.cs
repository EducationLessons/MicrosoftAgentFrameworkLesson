// Ders 2.44 (Background agent'lar): dersin endpoint'lerini /2-44 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_44_BackgroundAgents;

public static class Lesson
{
    public static void MapLesson244(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-44");

        OneAfterTheOther.Map(lesson);
        InTheBackground.Map(lesson);
    }
}
