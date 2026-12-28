// Ders 2.10 (Web araması ve code interpreter): Responses API client'ını kaydeder ve dersin endpoint'lerini /2-10 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class Lesson
{
    public static void AddLesson210(this WebApplicationBuilder builder)
    {
        ResponsesChatClient.Add(builder);
    }

    public static void MapLesson210(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-10");

        SearchTheWeb.Map(lesson);
        ShowSources.Map(lesson);
        RunCode.Map(lesson);
        ReadTheCost.Map(lesson);
    }
}
