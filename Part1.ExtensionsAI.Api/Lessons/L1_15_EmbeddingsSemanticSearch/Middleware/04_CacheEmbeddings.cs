// Embedding'leri cache'te saklar, böylece aynı metin için yeniden ödeme yapılmaz.

using System.Diagnostics;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Middleware;

public static class CacheEmbeddings
{
    private const string GeneratorKey = "cached-embeddings";

    public static void AddGenerator(IServiceCollection services)
    {
        // Bu cache API'nin belleğinde yaşar. Redis gibi başka bir IDistributedCache de aynı şekilde çalışır.
        IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

        services.AddKeyedEmbeddingGenerator(GeneratorKey, provider => provider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("embeddings"))
            .UseDistributedCache(cache);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cache-embeddings", CreateAsync);
    }

    private async static Task<CacheEmbeddingsResponse> CreateAsync(string text, [FromKeyedServices(GeneratorKey)] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        long start = Stopwatch.GetTimestamp();

        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync([text], cancellationToken: cancellationToken);

        // Cache'ten gelen embedding ücretsizdir, bu yüzden kullanım bilgisi olmadan gelir.
        return new CacheEmbeddingsResponse(
            embeddings[0].Vector.Length,
            embeddings.Usage?.InputTokenCount,
            Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
}

public record CacheEmbeddingsResponse(int Dimensions, long? PaidTokens, double Milliseconds);
