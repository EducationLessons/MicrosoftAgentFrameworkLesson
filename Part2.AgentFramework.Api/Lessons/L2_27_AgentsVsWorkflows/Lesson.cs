// Ders 2.27 (Agent mı, workflow mu?): dersin endpoint'lerini /2-27 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Concept;
using Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Overview;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows;

public static class Lesson
{
    public static void MapLesson227(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-27");

        AgentChoosesSteps.Map(lesson);
        CodeChoosesSteps.Map(lesson);
        FirstWorkflow.Map(lesson);
        WatchEvents.Map(lesson);
    }
}
