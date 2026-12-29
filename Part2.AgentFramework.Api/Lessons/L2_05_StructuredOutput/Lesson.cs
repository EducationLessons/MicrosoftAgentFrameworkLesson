// Ders 2.5 (Agent'larla yapılandırılmış çıktı): dersin endpoint'lerini /2-05 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class Lesson
{
    public static void MapLesson205(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-05");

        RunForAType.Map(lesson);
        AgentOrRunFormat.Map(lesson);
        UnreadableAnswer.Map(lesson);
    }
}
