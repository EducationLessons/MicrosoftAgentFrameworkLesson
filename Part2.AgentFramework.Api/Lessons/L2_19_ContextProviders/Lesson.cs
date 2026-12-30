// Ders 2.19 (Context provider'lar): dersin endpoint'lerini /2-19 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;

public static class Lesson
{
    public static void MapLesson219(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-19");

        TodaysFacts.Map(lesson);
        RememberTheUser.Map(lesson);
        SeeWhatWasAdded.Map(lesson);
    }
}
