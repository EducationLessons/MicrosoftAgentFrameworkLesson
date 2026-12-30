// Ders 3.8 (OpenTelemetry ve Aspire ile gözlemlenebilirlik): agent'ı ve metrikleri kaydeder, endpoint'leri /3-08 altında toplar.

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public static class Lesson
{
    public static void AddLesson308(this WebApplicationBuilder builder)
    {
        FlowerAgent.Register(builder);
        CountTokens.Register(builder);
        MeasureCost.Register(builder);
        HideContent.Register(builder);
    }

    public static void MapLesson308(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-08");

        ReadTrace.Map(lesson);
        CountTokens.Map(lesson);
        MeasureCost.Map(lesson);
        HideContent.Map(lesson);
        FindRun.Map(lesson);
    }
}
