namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class Lesson
{
    public static void AddLesson114(this WebApplicationBuilder builder)
    {
        // Registers Redis as IDistributedCache. No health check: the other lessons must also run without Redis.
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
