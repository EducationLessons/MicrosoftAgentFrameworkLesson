// Bir sorguya anlamca en yakın müşteri mesajlarını bulur.

using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Basics;

public static class FindClosestTexts
{
    private readonly static string[] CustomerMessages =
    [
        "Pil iki saat sonra bitiyor.",
        "Kargo üç gün geç geldi.",
        "Ekranın köşesinde bir çatlak var.",
        "Tek bir sipariş için benden iki kez ücret alındı.",
        "Hoparlörün sesi çok kısık."
    ];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/find-closest-texts", FindAsync);
    }

    private async static Task<ClosestText[]> FindAsync(string query, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // 1. Mesajları ve sorguyu vektöre çevir. İkisi için de aynı modeli kullan.
        GeneratedEmbeddings<Embedding<float>> messages = await generator.GenerateAsync(CustomerMessages, cancellationToken: cancellationToken);
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        // 2. Sorguyu her mesajla karşılaştır ve en yakın olanı başa koy.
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
