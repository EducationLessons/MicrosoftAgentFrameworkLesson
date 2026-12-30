// Ders 2.23 (Middleware kapsamı ve paylaşılan durum): dersin endpoint'lerini /2-23 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.Scope;
using Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState;

public static class Lesson
{
    public static void MapLesson223(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-23");

        EveryRunOrOneRun.Map(lesson);
        ChatClientForOneRun.Map(lesson);
        FunctionMiddlewareOrder.Map(lesson);
        DataForOneRun.Map(lesson);
        DataInTheSession.Map(lesson);
        FieldSharedByAll.Map(lesson);
    }
}
