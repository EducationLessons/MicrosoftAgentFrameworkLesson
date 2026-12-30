// Ders 3.12 (Container Apps ve Kubernetes): Redis'i kaydeder, endpoint'leri /3-12 altında toplar. Hedeflerin ayarları AppHost projesindedir.

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public static class Lesson
{
    public static void AddLesson312(this WebApplicationBuilder builder)
    {
        // "cache", AppHost'taki Redis kaynağının adıdır. Redis'i readiness probe'u kendisi kontrol eder.
        builder.AddKeyedRedisClient("cache", settings => settings.DisableHealthChecks = true);
    }

    public static void MapLesson312(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-12");

        StreamFromPod.Map(lesson);
        SlowAnswer.Map(lesson);
        Probes.Map(lesson);
        SharedChat.Map(lesson);
    }
}
