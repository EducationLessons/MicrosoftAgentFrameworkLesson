// Ders 2.30 (Workflow içinde agent'lar): dersin endpoint'lerini /2-30 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_30_AgentsInWorkflows;

public static class Lesson
{
    public static void MapLesson230(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-30");

        AgentAsStep.Map(lesson);
        TypedResult.Map(lesson);
        StreamAgentText.Map(lesson);
        WorkflowAsAgent.Map(lesson);
    }
}
