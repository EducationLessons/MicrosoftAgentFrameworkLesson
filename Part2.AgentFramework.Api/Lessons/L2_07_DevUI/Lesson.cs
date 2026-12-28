namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class Lesson
{
    public static void AddLesson207(this WebApplicationBuilder builder)
    {
        RegisterAgents.AddAgents(builder);
        AddDevUi.AddServices(builder);
    }

    public static void MapLesson207(this WebApplication app)
    {
        // DevUI needs fixed addresses, so these are not under /2-07: /devui, /meta and /v1.
        AddDevUi.Map(app);

        RouteGroupBuilder lesson = app.MapGroup("/2-07");

        AskRegisteredAgent.Map(lesson);
    }
}
