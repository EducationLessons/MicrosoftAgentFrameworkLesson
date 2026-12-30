// Ders 2.29 (Workflow builder ve çalıştırma): dersin endpoint'lerini /2-29 altında toplar. Hiçbiri model çağırmaz.

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class Lesson
{
    public static void MapLesson229(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-29");

        BuilderChecks.Map(lesson);
        WaysToRun.Map(lesson);
        Supersteps.Map(lesson);
        ReuseWorkflow.Map(lesson);
        SharedWorkflow.Map(lesson);
        SubWorkflow.Map(lesson);
        Visualize.Map(lesson);
    }
}
