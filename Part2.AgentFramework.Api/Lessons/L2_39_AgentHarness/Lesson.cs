// Ders 2.39 (Agent Harness: planlama, todo listesi ve döngü): dersin endpoint'lerini /2-39 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class Lesson
{
    public static void MapLesson239(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-39");

        PlainAgent.Map(lesson);
        HarnessWithTodos.Map(lesson);
        PlanMode.Map(lesson);
        ExecuteMode.Map(lesson);
        LoopUntilDone.Map(lesson);
    }
}
