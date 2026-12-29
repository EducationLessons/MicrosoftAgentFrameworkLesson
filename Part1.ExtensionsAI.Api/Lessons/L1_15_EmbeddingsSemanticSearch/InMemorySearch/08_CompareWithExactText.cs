// Anlama göre arama ile tam metin eşleşmesinin sonuçlarını yan yana karşılaştırır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.InMemorySearch;

public static class CompareWithExactText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-with-exact-text", CompareAsync);
    }

    private async static Task<CompareWithExactTextResponse> CompareAsync(string query, ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Anlama göre arama: her zaman bir şey bulur ama her zaman doğru şeyi bulmaz.
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);
        IEnumerable<SearchHit> byMeaning = index.Search(queryVector).Take(2);

        // Tam metin eşleşmesiyle arama: makaleyi yalnızca sorguyu harfi harfine içeriyorsa bulur. Model gerekmez.
        IEnumerable<string> byExactText = HelpArticles.All
            .Where(article => $"{article.Title}. {article.Text}".Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(article => article.Title);

        return new CompareWithExactTextResponse([.. byMeaning], [.. byExactText]);
    }
}

public record CompareWithExactTextResponse(SearchHit[] ByMeaning, string[] ByExactText);
