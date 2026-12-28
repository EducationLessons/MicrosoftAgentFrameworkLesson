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
