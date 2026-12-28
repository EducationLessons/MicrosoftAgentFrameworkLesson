using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class HybridSearch
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/hybrid-search", SearchAsync);
    }

    private static async Task<IResult> SearchAsync(string? question, SupportContext support, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Ask each search for more results than you return. One DbContext runs one query at a time.
        List<FullTextHit> fullTextHits = await FullTextSearch.FindAsync(support, question, top: 5, cancellationToken);
        List<VectorHit> vectorHits = await VectorSearch.FindAsync(support, generator, question, top: 5, cancellationToken);

        // Only the position in each list counts. An article that is in both lists gets both scores.
        IEnumerable<HybridHit> hits = fullTextHits.Select((hit, index) => new HybridHit(hit.Id, hit.Title, Score(index)))
            .Concat(vectorHits.Select((hit, index) => new HybridHit(hit.Id, hit.Title, Score(index))))
            .GroupBy(hit => hit.Id)
            .Select(sameArticle => new HybridHit(sameArticle.Key, sameArticle.First().Title, sameArticle.Sum(hit => hit.Score)))
            .OrderByDescending(hit => hit.Score)
            .Take(2);

        return Results.Ok(hits);
    }

    // Reciprocal Rank Fusion (RRF): 1 / (60 + position). The first position is 1, but the first index is 0.
    private static double Score(int index) => 1.0 / (60 + index + 1);
}

public record HybridHit(int Id, string Title, double Score);
