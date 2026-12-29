// Ders 2.3 (Agent'larda akış): dersin endpoint'lerini /2-03 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class Lesson
{
    public static void MapLesson203(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-03");

        TwoWaysToRun.Map(lesson);
        UpdatesToResponse.Map(lesson);
        ServerSentEvents.Map(lesson);
        CancelRun.Map(lesson);
    }
}
