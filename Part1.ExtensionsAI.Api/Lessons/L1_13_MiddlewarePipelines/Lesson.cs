// Ders 1.13 (Middleware pipeline'ları): dersin istemcilerini kaydeder ve endpoint'lerini /1-13 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class Lesson
{
    public static void AddLesson113(this WebApplicationBuilder builder)
    {
        FirstPipeline.AddClient(builder);
        OrderMatters.AddClients(builder.Services);
        InlineMiddleware.AddClient(builder.Services);
        MiddlewareClass.AddClient(builder.Services);
        RemovePrivateData.AddClient(builder.Services);
        LimitCalls.AddClient(builder.Services);
    }

    public static void MapLesson113(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-13");

        FirstPipeline.Map(lesson);
        OrderMatters.Map(lesson);
        InlineMiddleware.Map(lesson);
        MiddlewareClass.Map(lesson);
        RemovePrivateData.Map(lesson);
        LimitCalls.Map(lesson);
    }
}
