namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class Lesson
{
    public static void MapLesson202(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-02");

        CreateAndRun.Map(lesson);
        InstructionsAndName.Map(lesson);
        RunOptions.Map(lesson);
    }
}
