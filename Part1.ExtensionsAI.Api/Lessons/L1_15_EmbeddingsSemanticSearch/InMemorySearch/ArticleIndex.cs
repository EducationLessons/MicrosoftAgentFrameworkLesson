// Vektörler üzerinde arama yapan basit index'i tanımlar.

using System.Numerics.Tensors;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.InMemorySearch;

// Makaleleri ve vektörlerini bellekte tutar. API durduğunda silinirler.
public class ArticleIndex
{
    public IReadOnlyList<IndexedArticle> Items { get; set; } = [];

    // Sorguyu her makaleyle karşılaştırır. En yakın makale başta gelir.
    public IEnumerable<SearchHit> Search(ReadOnlyMemory<float> queryVector)
    {
        return Items
            .Select(item => new SearchHit(item.Article.Title, TensorPrimitives.CosineSimilarity(queryVector.Span, item.Vector.Span)))
            .OrderByDescending(hit => hit.Score);
    }
}

public record IndexedArticle(HelpArticle Article, ReadOnlyMemory<float> Vector);

public record SearchHit(string Title, float Score);
