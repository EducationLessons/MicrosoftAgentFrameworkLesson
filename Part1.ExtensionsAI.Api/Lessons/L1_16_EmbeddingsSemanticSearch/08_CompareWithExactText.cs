using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_EmbeddingsSemanticSearch;

public static class CompareWithExactText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-with-exact-text", CompareAsync);
    }

    private static async Task<CompareWithExactTextResponse> CompareAsync(string query, ArticleIndex index, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Search by meaning: always finds something, but not always the right thing.
        ReadOnlyMemory<float> queryVector = await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken);
        IEnumerable<SearchHit> byMeaning = index.Search(queryVector).Take(2);

        // Search by exact text: finds an article only when it contains the query letter by letter. No model needed.
        IEnumerable<string> byExactText = HelpArticles.All
            .Where(article => $"{article.Title}. {article.Text}".Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(article => article.Title);

        return new CompareWithExactTextResponse([.. byMeaning], [.. byExactText]);
    }
}

public record CompareWithExactTextResponse(SearchHit[] ByMeaning, string[] ByExactText);
