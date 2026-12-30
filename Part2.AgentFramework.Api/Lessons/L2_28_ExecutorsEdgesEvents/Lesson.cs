// Ders 2.28 (Executor'lar, edge'ler ve event'ler): dersin endpoint'lerini /2-28 altında toplar. Hiçbiri model çağırmaz.

using Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;
using Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Events;
using Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Executors;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents;

public static class Lesson
{
    public static void MapLesson228(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-28");

        ClassExecutor.Map(lesson);
        SeveralMessageTypes.Map(lesson);
        FunctionExecutor.Map(lesson);
        SendOrYield.Map(lesson);
        DirectEdge.Map(lesson);
        ConditionalEdge.Map(lesson);
        SwitchCase.Map(lesson);
        FanOut.Map(lesson);
        FanIn.Map(lesson);
        BuiltInEvents.Map(lesson);
        OwnEvents.Map(lesson);
        StreamEvents.Map(lesson);
    }
}
