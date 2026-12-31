// Ders 2.48 (Bir agent'a red teaming): dersin endpoint'lerini /2-48 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

public static class Lesson
{
    public static void MapLesson248(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-48");

        OneAttack.Map(lesson);
        AttackTheAgent.Map(lesson);
        AttackTheDefendedAgent.Map(lesson);
    }
}
