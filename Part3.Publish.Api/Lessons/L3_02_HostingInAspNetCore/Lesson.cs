// Ders 3.2 (ASP.NET Core'da agent barındırma): agent'ları bir kez kaydeder, endpoint'leri /3-02 altında toplar.

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public static class Lesson
{
    public static void AddLesson302(this WebApplicationBuilder builder)
    {
        InjectAgent.Register(builder);
        TwoAgents.Register(builder);
        Chat.Register(builder);
        ScopedTool.Register(builder);
        ErrorsAndTimeLimit.Register(builder);
    }

    public static void MapLesson302(this WebApplication app)
    {
        // Yalnızca WithRequestTimeout kullanan endpoint'leri etkiler.
        app.UseRequestTimeouts();

        RouteGroupBuilder lesson = app.MapGroup("/3-02");

        InjectAgent.Map(lesson);
        TwoAgents.Map(lesson);
        Chat.Map(lesson);
        ScopedTool.Map(lesson);
        ErrorsAndTimeLimit.Map(lesson);
    }
}
