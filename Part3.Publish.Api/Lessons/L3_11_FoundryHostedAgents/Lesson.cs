// Ders 3.11 (Foundry Hosted Agents): hosted agent'ı çağıran endpoint'i /3-11 altında açar.

namespace Part3.Publish.Api.Lessons.L3_11_FoundryHostedAgents;

public static class Lesson
{
    public static void MapLesson311(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-11");

        AskHostedAgent.Map(lesson);
    }
}
