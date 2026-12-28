using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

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

    private static async Task<CountTokensResponse> CreateAsync(string text, [FromKeyedServices(GeneratorKey)] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // This method returns only the vector, so the endpoint cannot see the token usage. The layer can.
        ReadOnlyMemory<float> vector = await generator.GenerateVectorAsync(text, cancellationToken: cancellationToken);

        // GetService finds a layer inside the pipeline.
        long tokensSinceStart = generator.GetRequiredService<TokenCounter>().TotalTokens;

        return new CountTokensResponse(vector.Length, tokensSinceStart);
    }
}

// Our middleware: it passes every call on and adds up the tokens.
public class TokenCounter(IEmbeddingGenerator<string, Embedding<float>> innerGenerator)
    : DelegatingEmbeddingGenerator<string, Embedding<float>>(innerGenerator)
{
    private long _totalTokens;

    public long TotalTokens => Interlocked.Read(ref _totalTokens);

    public override async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
        IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        GeneratedEmbeddings<Embedding<float>> embeddings = await base.GenerateAsync(values, options, cancellationToken);

        // Many requests can run at the same time, so a normal += is not safe here.
        Interlocked.Add(ref _totalTokens, embeddings.Usage?.InputTokenCount ?? 0);

        return embeddings;
    }
}

public record CountTokensResponse(int Dimensions, long TokensSinceStart);
