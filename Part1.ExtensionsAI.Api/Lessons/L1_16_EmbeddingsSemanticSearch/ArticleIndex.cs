using System.Numerics.Tensors;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

// Holds the articles and their vectors in memory. They are gone when the API stops.
public class ArticleIndex
{
    public IReadOnlyList<IndexedArticle> Items { get; set; } = [];

    // Compares the query with every article. The closest article comes first.
    public IEnumerable<SearchHit> Search(ReadOnlyMemory<float> queryVector)
    {
        return Items
            .Select(item => new SearchHit(item.Article.Title, TensorPrimitives.CosineSimilarity(queryVector.Span, item.Vector.Span)))
            .OrderByDescending(hit => hit.Score);
    }
}

public record IndexedArticle(HelpArticle Article, ReadOnlyMemory<float> Vector);

public record SearchHit(string Title, float Score);
