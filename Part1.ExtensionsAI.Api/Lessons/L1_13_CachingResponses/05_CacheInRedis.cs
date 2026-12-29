// Aynı cache'i Redis'te tutar. Cevaplar API yeniden başlatıldığında silinmez ve birden çok API örneği aynı cache'i paylaşır.

using System.Diagnostics;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using StackExchange.Redis;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_CachingResponses;

public static class CacheInRedis
{
    private const string ClientKey = "cache-in-redis";

    // AppHost'taki Redis kaynağının adı. Aspire bağlantı bilgisini bu adla verir.
    private const string RedisName = "cache";

    public static void AddClient(WebApplicationBuilder builder)
    {
        // Redis bağlantısı. Health check yok: diğer dersler Redis olmadan da çalışmalıdır.
        builder.AddKeyedRedisClient(RedisName, settings => settings.DisableHealthChecks = true);

        // Anahtarlı kayıt: diğer örnekler bellekteki anahtarsız IDistributedCache'i kullanmaya devam eder.
        // AddKeyedRedisDistributedCache burada işe yaramaz, çünkü anahtarsız IDistributedCache'i Redis ile değiştirir.
        builder.Services.AddKeyedSingleton<IDistributedCache>(RedisName, (provider, _) => new RedisCache(new RedisCacheOptions
        {
            ConnectionMultiplexerFactory = () => Task.FromResult(provider.GetRequiredKeyedService<IConnectionMultiplexer>(RedisName))
        }));

        // Pipeline 01 ile aynıdır, yalnızca cache'in durduğu yer değişir.
        builder.Services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use((innerClient, provider) => new DistributedCachingChatClient(
                innerClient, provider.GetRequiredKeyedService<IDistributedCache>(RedisName)));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cache-in-redis", AskAsync);
    }

    private async static Task<CacheInRedisResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

        return new CacheInRedisResponse(response.RawRepresentation is null, Math.Round(elapsed.TotalMilliseconds, 1), response.Text);
    }
}

public record CacheInRedisResponse(bool FromCache, double Milliseconds, string Answer);
