// Benzerlik sorgusunu SQL Server'da çalıştırır: sorguya anlamca en yakın üç makaleyi bulur.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_EmbeddingsSemanticSearch.SqlServer;

public static class SearchArticlesInSqlServer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/sql-server/search-articles", SearchAsync);
    }

    private async static Task<IResult> SearchAsync(string? query, HelpCenterContext helpCenter, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.Problem("'query' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Makaleler için kullanılan modelin aynısını kullanın.
        var queryVector = new SqlVector<float>(await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken));

        // EF Core bunu VECTOR_DISTANCE('cosine', ...) olarak SQL'e çevirir. Karşılaştırmayı API değil, veritabanı yapar.
        // Mesafe benzerliğin tersidir: en küçük mesafe başta gelir ve benzerlik = 1 - mesafe.
        List<SqlSearchHit> closestArticles = await helpCenter.Articles
            .Select(article => new { article.Title, Distance = EF.Functions.VectorDistance("cosine", article.Embedding, queryVector) })
            .OrderBy(article => article.Distance)
            .Take(3)
            .Select(article => new SqlSearchHit(article.Title, article.Distance, 1 - article.Distance))
            .ToListAsync(cancellationToken);

        return Results.Ok(closestArticles);
    }
}

public record SqlSearchHit(string Title, double Distance, double Similarity);
