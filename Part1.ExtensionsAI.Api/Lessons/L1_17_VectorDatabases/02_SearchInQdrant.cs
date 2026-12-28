using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class SearchInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-in-qdrant", SearchAsync);
    }

    private static async Task<IResult> SearchAsync(string? query, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.Problem("The 'query' parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        if (!await books.CollectionExistsAsync(cancellationToken))
        {
            return Results.Problem("There are no books yet. Call POST /1-17/save-to-qdrant first.", statusCode: StatusCodes.Status409Conflict);
        }

        // The store turns the query into a vector, and Qdrant finds the closest ones.
        List<QdrantHit> hits = await books.SearchAsync(query, top: 3, cancellationToken: cancellationToken)
            .Select(result => new QdrantHit(result.Record.Title, result.Record.Genre, result.Score))
            .ToListAsync(cancellationToken);

        return Results.Ok(hits);
    }
}

public record QdrantHit(string Title, string Genre, double? Score);
