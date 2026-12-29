// Ders 2.6 (Agent'larla görselleri kullanma): dersin endpoint'lerini /2-06 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_06_MultiModels;

public static class Lesson
{
    public static void MapLesson206(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-06");

        CompareImages.Map(lesson);
        FollowUpQuestion.Map(lesson);
        ReadOnce.Map(lesson);
    }
}
