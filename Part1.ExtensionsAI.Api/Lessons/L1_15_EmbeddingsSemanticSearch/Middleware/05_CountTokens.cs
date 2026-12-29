// Embedding çağrılarının harcadığı token'ları kendi middleware'imizle sayar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Middleware;

public static class CountTokens
{
    private const string GeneratorKey = "counted-embeddings";

    public static void AddGenerator(IServiceCollection services)
    {
        services.AddKeyedEmbeddingGenerator(GeneratorKey, provider => provider.GetRequiredKeyedService<IEmbeddingGenerator<string, Embedding<float>>>("embeddings"))
            .Use(innerGenerator => new TokenCounter(innerGenerator));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/count-tokens", CreateAsync);
    }

    private async static Task<CountTokensResponse> CreateAsync(string text, [FromKeyedServices(GeneratorKey)] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Bu metot yalnızca vektörü döndürür, bu yüzden endpoint token kullanımını göremez. Katman görebilir.
        ReadOnlyMemory<float> vector = await generator.GenerateVectorAsync(text, cancellationToken: cancellationToken);

        // GetService, pipeline içindeki bir katmanı bulur.
        long tokensSinceStart = generator.GetRequiredService<TokenCounter>().TotalTokens;

        return new CountTokensResponse(vector.Length, tokensSinceStart);
    }
}

// Bizim middleware'imiz: her çağrıyı iletir ve token'ları toplar.
public class TokenCounter(IEmbeddingGenerator<string, Embedding<float>> innerGenerator)
    : DelegatingEmbeddingGenerator<string, Embedding<float>>(innerGenerator)
{
    private long _totalTokens;

    public long TotalTokens => Interlocked.Read(ref _totalTokens);

    public override async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        GeneratedEmbeddings<Embedding<float>> embeddings = await base.GenerateAsync(values, options, cancellationToken);

        // Aynı anda birçok istek çalışabilir, bu yüzden normal bir += burada güvenli değildir.
        Interlocked.Add(ref _totalTokens, embeddings.Usage?.InputTokenCount ?? 0);

        return embeddings;
    }
}

public record CountTokensResponse(int Dimensions, long TokensSinceStart);
