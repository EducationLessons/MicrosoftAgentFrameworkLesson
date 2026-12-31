// Ders 2.42 (Dinamik tool'lar): dersin endpoint'lerini /2-42 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class Lesson
{
    public static void MapLesson242(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-42");

        LoadToolsOnDemand.Map(lesson);
        CompareTokens.Map(lesson);
        NextRunStartsOver.Map(lesson);
    }
}
