using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class CompareTwoTexts
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-two-texts", CompareAsync);
    }

    private static async Task<CompareTwoTextsResponse> CompareAsync(string first, string second, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Both texts go to the model in one call.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync([first, second], cancellationToken: cancellationToken);

        // The higher the number, the closer the two texts are.
        float similarity = TensorPrimitives.CosineSimilarity(embeddings[0].Vector.Span, embeddings[1].Vector.Span);

        return new CompareTwoTextsResponse(similarity);
    }
}

public record CompareTwoTextsResponse(float Similarity);
