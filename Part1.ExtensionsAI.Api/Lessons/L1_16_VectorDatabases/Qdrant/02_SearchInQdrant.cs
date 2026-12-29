// Qdrant'ta bir sorguya anlamca en yakın kitapları bulur.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.Qdrant;

public static class SearchInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-in-qdrant", SearchAsync);
    }

    private async static Task<IResult> SearchAsync(string? query, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.Problem("'query' parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        if (!await books.CollectionExistsAsync(cancellationToken))
        {
            return Results.Problem("Henüz kitap yok. Önce POST /1-16/save-to-qdrant çağrısını yapın.", statusCode: StatusCodes.Status409Conflict);
        }

        // Store sorguyu vektöre çevirir, Qdrant da en yakın olanları bulur.
        List<QdrantHit> hits = await books.SearchAsync(query, top: 3, cancellationToken: cancellationToken)
            .Select(result => new QdrantHit(result.Record.Title, result.Record.Genre, result.Score))
            .ToListAsync(cancellationToken);

        return Results.Ok(hits);
    }
}

public record QdrantHit(string Title, string Genre, double? Score);
