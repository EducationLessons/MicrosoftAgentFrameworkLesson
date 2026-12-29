// Ders 1.12 (Middleware pipeline'ları): dersin istemcilerini kaydeder ve endpoint'lerini /1-12 altında toplar.

using Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.CustomMiddleware;
using Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Pipelines;
using Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Protection;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines;

public static class Lesson
{
    public static void AddLesson112(this WebApplicationBuilder builder)
    {
        FirstPipeline.AddClient(builder);
        OrderMatters.AddClients(builder.Services);
        InlineMiddleware.AddClient(builder.Services);
        MiddlewareClass.AddClient(builder.Services);
        RemovePrivateData.AddClient(builder.Services);
        LimitCalls.AddClient(builder.Services);
    }

    public static void MapLesson112(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-12");

        FirstPipeline.Map(lesson);
        OrderMatters.Map(lesson);
        InlineMiddleware.Map(lesson);
        MiddlewareClass.Map(lesson);
        RemovePrivateData.Map(lesson);
        LimitCalls.Map(lesson);
    }
}
