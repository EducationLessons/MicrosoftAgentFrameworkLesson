// Ders 1.13 (Cevapları cache'leme): cache'leri ve cache'li istemcileri kaydeder, endpoint'leri /1-13 altında toplar.

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_CachingResponses;

public static class Lesson
{
    public static void AddLesson113(this WebApplicationBuilder builder)
    {
        // 01-04 numaralı örneklerin IDistributedCache'i: API'nin belleğinde yaşar, Docker gerektirmez.
        builder.Services.AddDistributedMemoryCache();

        MissAndHit.AddClient(builder.Services);
        Expiry.AddClient(builder.Services);
        CacheAndTools.AddClients(builder.Services);
        CacheInRedis.AddClient(builder);
    }

    public static void MapLesson113(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-13");

        MissAndHit.Map(lesson);
        CacheKey.Map(lesson);
        Expiry.Map(lesson);
        CacheAndTools.Map(lesson);
        CacheInRedis.Map(lesson);
    }
}
