// Ders 2.26 (Prompt injection ve agent güvenliği): dersin endpoint'lerini /2-26 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public static class Lesson
{
    public static void MapLesson226(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-26");

        TooManyTools.Map(lesson);
        FewestTools.Map(lesson);
        ApprovalForActions.Map(lesson);
        MarkUntrustedText.Map(lesson);
        CheckTheReply.Map(lesson);
    }
}
