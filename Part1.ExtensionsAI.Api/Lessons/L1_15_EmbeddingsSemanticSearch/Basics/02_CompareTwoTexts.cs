// İki metnin anlamca ne kadar yakın olduğunu cosine similarity ile ölçer.

using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.Basics;

public static class CompareTwoTexts
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-two-texts", CompareAsync);
    }

    private async static Task<CompareTwoTextsResponse> CompareAsync(string first, string second, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // İki metin de modele tek çağrıda gider.
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync([first, second], cancellationToken: cancellationToken);

        // Sayı ne kadar yüksekse iki metin birbirine o kadar yakındır.(Kosinüs benzerliği )
        float similarity = TensorPrimitives.CosineSimilarity(embeddings[0].Vector.Span, embeddings[1].Vector.Span);

        return new CompareTwoTextsResponse(similarity);
    }
}

public record CompareTwoTextsResponse(float Similarity);
