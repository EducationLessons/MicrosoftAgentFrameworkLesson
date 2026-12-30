// Ders 2.31 (Workflow'da insan kararı): süre kontrolünü kaydeder ve dersin endpoint'lerini /2-31 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

public static class Lesson
{
    public static void AddLesson231(this WebApplicationBuilder builder)
    {
        builder.Services.AddHostedService<CloseLateRefunds>();
    }

    public static void MapLesson231(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-31");

        AskAndContinue.Map(lesson);
        StartRefund.Map(lesson);
        DecideRefund.Map(lesson);
    }
}
