// Kelime ve vektör aramasının sonuçlarını Reciprocal Rank Fusion (RRF) ile tek listede birleştirir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_HybridSearch;

public static class HybridSearch
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/hybrid-search", SearchAsync);
    }

    private async static Task<IResult> SearchAsync(string? question, SupportContext support, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Her aramadan, döndüreceğinizden daha fazla sonuç isteyin. Bir DbContext aynı anda tek sorgu çalıştırır.
        List<FullTextHit> fullTextHits = await FullTextSearch.FindAsync(support, question, top: 5, cancellationToken);
        List<VectorHit> vectorHits = await VectorSearch.FindAsync(support, generator, question, top: 5, cancellationToken);

        // Yalnızca her listedeki sıra önemlidir. İki listede de bulunan makale iki puanı da alır.
        IEnumerable<HybridHit> hits = fullTextHits.Select((hit, index) => new HybridHit(hit.Id, hit.Title, Score(index)))
            .Concat(vectorHits.Select((hit, index) => new HybridHit(hit.Id, hit.Title, Score(index))))
            .GroupBy(hit => hit.Id)
            .Select(sameArticle => new HybridHit(sameArticle.Key, sameArticle.First().Title, sameArticle.Sum(hit => hit.Score)))
            .OrderByDescending(hit => hit.Score)
            .Take(2);

        return Results.Ok(hits);
    }

    // Reciprocal Rank Fusion (RRF): 1 / (60 + sıra). İlk sıra 1'dir ama ilk index 0'dır.
    private static double Score(int index) => 1.0 / (60 + index + 1);
}

public record HybridHit(int Id, string Title, double Score);
