// Ders 2.9 (Tool çağrılarına insan onayı): dersin endpoint'lerini /2-09 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class Lesson
{
    public static void MapLesson209(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-09");

        AskTheAgent.Map(lesson);
        ApproveOrReject.Map(lesson);
        NoDecision.Map(lesson);
        AlwaysApprove.Map(lesson);
    }
}
