// Ders 3.10 (Aspire ile container'lar): agent'ları kaydeder, endpoint'leri /3-10 altında toplar. Container'ların modeli AppHost projesindedir.

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

public static class Lesson
{
    public static void AddLesson310(this WebApplicationBuilder builder)
    {
        // "cache", Redis kaynağının adıdır. Health check yok: diğer dersler Redis olmadan da çalışmalıdır.
        builder.AddRedisClient("cache", settings => settings.DisableHealthChecks = true);

        ChatInMemory.Register(builder);
        ChatInRedis.Register(builder);
    }

    public static void MapLesson310(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/3-10");

        WhoAnswered.Map(lesson);
        ChatInMemory.Map(lesson);
        ChatInRedis.Map(lesson);

        // ServiceDefaults /health adresini yalnızca Development'ta açar. Gateway'in container'larda da bir cevaba ihtiyacı vardır.
        lesson.MapHealthChecks("/ready");
    }
}
