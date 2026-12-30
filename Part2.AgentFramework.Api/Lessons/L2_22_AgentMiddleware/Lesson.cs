// Ders 2.22 (Agent ve chat düzeyinde middleware): RunTimer'ı kaydeder ve dersin endpoint'lerini /2-22 altında toplar.

using Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.AgentLayer;
using Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.ChatLayer;
using Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.Layers;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware;

public static class Lesson
{
    public static void AddLesson222(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<RunTimer>();
    }

    public static void MapLesson222(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-22");

        ThreeLayers.Map(lesson);
        MeasureRun.Map(lesson);
        KeepStreaming.Map(lesson);
        BlockTool.Map(lesson);
        EachModelCall.Map(lesson);
        AroundTheToolLoop.Map(lesson);
    }
}
