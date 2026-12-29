// Ders 1.14 (Cevapları cache'leme): Redis'i ve cache'li istemcileri kaydeder, endpoint'leri /1-14 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class Lesson
{
    public static void AddLesson114(this WebApplicationBuilder builder)
    {
        // Redis'i IDistributedCache olarak kaydeder. Health check yok: diğer dersler Redis olmadan da çalışmalıdır.
        builder.AddRedisDistributedCache("cache", settings => settings.DisableHealthChecks = true);

        MissAndHit.AddClient(builder.Services);
        Expiry.AddClient(builder.Services);
        CacheAndTools.AddClients(builder.Services);
    }

    public static void MapLesson114(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-14");

        MissAndHit.Map(lesson);
        CacheKey.Map(lesson);
        Expiry.Map(lesson);
        CacheAndTools.Map(lesson);
    }
}
