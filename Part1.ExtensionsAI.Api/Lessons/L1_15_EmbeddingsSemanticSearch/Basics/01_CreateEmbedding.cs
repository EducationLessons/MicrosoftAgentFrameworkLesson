// Bir metni, anlamını temsil eden sayılara (embedding vektörüne) çevirir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Basics;

public static class CreateEmbedding
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/create-embedding", CreateAsync);
    }

    private async static Task<IResult> CreateAsync(string? text, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Results.Problem("'text' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Girdi bir metin listesidir. Sonuçta her metin için aynı sırayla bir embedding bulunur.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync([text], cancellationToken: cancellationToken);

        ReadOnlyMemory<float> vector = embeddings[0].Vector;

        return Results.Ok(new CreateEmbeddingResponse(
            vector.Length,
            vector.ToArray(),
            embeddings.Usage?.InputTokenCount));
    }
}

public record CreateEmbeddingResponse(int Dimensions, float[] FirstNumbers, long? InputTokens);
