using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class FindClosestTexts
{
    private static readonly string[] CustomerMessages =
    [
        "The battery is empty after two hours.",
        "The parcel arrived three days late.",
        "There is a crack in the corner of the screen.",
        "I was charged twice for one order.",
        "The speaker is much too quiet."
    ];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/find-closest-texts", FindAsync);
    }

    private static async Task<ClosestText[]> FindAsync(string query, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // 1. Turn the messages and the query into vectors. Use the same model for both.
        GeneratedEmbeddings<Embedding<float>> messages = await generator.GenerateAsync(CustomerMessages, cancellationToken: cancellationToken);
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        // 2. Compare the query with every message, and put the closest first.
        return
        [
            .. CustomerMessages
                .Select((text, index) => new ClosestText(text, TensorPrimitives.CosineSimilarity(queryVector.Span, messages[index].Vector.Span)))
                .OrderByDescending(message => message.Similarity)
                .Take(3)
        ];
    }
}

public record ClosestText(string Text, float Similarity);
