// Kamp alanının belgelerinde anlama göre arama yapar. Belgelerin vektörlerini bellekte tutar.

using System.Numerics.Tensors;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_21_RagWithAgent;

public class CampsiteSearch([FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator)
{
    // Daha zayıf eşleşmeler elenir. Bu değeri kendi belgeleriniz ve embedding modelinizle ölçün.
    private const float MinimumScore = 0.3f;

    private IndexedDocument[]? _index;

    // TextSearchProvider'ın beklediği imza: bir metin girer, en iyi belgeler çıkar.
    public async Task<IEnumerable<TextSearchProvider.TextSearchResult>> SearchAsync(string query, CancellationToken cancellationToken)
    {
        // İlk arama tüm belgelerin vektörlerini oluşturur. Sonraki aramalar onları yeniden kullanır.
        _index ??= await CreateIndexAsync(cancellationToken);
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);

        return
        [
            .. _index
                .Select(item => (item.Document, Score: TensorPrimitives.CosineSimilarity(queryVector.Span, item.Vector.Span)))
                .Where(hit => hit.Score >= MinimumScore)
                .OrderByDescending(hit => hit.Score)
                .Take(2)
                .Select(hit => new TextSearchProvider.TextSearchResult
                {
                    SourceName = hit.Document.Name,
                    SourceLink = hit.Document.Link,
                    Text = hit.Document.Text
                })
        ];
    }

    private async Task<IndexedDocument[]> CreateIndexAsync(CancellationToken cancellationToken)
    {
        IEnumerable<string> texts = CampsiteDocuments.All.Select(document => $"{document.Name}. {document.Text}");
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        return [.. CampsiteDocuments.All.Zip(embeddings, (document, embedding) => new IndexedDocument(document, embedding.Vector))];
    }

    private sealed record IndexedDocument(CampsiteDocument Document, ReadOnlyMemory<float> Vector);
}
