using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class FilterInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/filter-in-qdrant", SearchAsync);
    }

    private static async Task<List<QdrantHit>> SearchAsync(string query, string genre, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Qdrant checks the filter itself. Books of another genre are not candidates at all.
        var options = new VectorSearchOptions<BookRecord>
        {
            Filter = book => book.Genre == genre
        };

        return await books.SearchAsync(query, top: 3, options, cancellationToken)
            .Select(result => new QdrantHit(result.Record.Title, result.Record.Genre, result.Score))
            .ToListAsync(cancellationToken);
    }
}
