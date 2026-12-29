// Makaleleri, sorudaki kelimelere göre SQL Server full-text search ile bulur.

using Microsoft.EntityFrameworkCore;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_HybridSearch;

public static class FullTextSearch
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/full-text-search", SearchAsync);
    }

    private async static Task<List<FullTextHit>> SearchAsync(string question, SupportContext support, CancellationToken cancellationToken)
    {
        return await FindAsync(support, question, top: 2, cancellationToken);
    }

    public async static Task<List<FullTextHit>> FindAsync(SupportContext support, string question, int top, CancellationToken cancellationToken)
    {
        // FreeTextTable, sorudaki bir kelimeyi içeren her makalenin anahtarını ve rank değerini döndürür.
        return await support.Articles.FreeTextTable<Article, int>(question, topN: top)
            .Join(support.Articles, match => match.Key, article => article.Id, (match, article) => new { article.Id, article.Title, match.Rank })
            .OrderByDescending(hit => hit.Rank)
            .Select(hit => new FullTextHit(hit.Id, hit.Title, hit.Rank))
            .ToListAsync(cancellationToken);
    }
}

public record FullTextHit(int Id, string Title, int Rank);
