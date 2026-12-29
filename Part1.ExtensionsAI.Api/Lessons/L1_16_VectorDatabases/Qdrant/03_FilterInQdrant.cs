// Qdrant'taki vektör aramasını kitap türüne göre filtreler.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.Qdrant;

public static class FilterInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/filter-in-qdrant", SearchAsync);
    }

    private async static Task<List<QdrantHit>> SearchAsync(string query, string genre, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Filtreyi Qdrant kendisi uygular. Başka türdeki kitaplar hiç aday olmaz.
        var options = new VectorSearchOptions<BookRecord>
        {
            Filter = book => book.Genre == genre
        };

        return await books.SearchAsync(query, top: 3, options, cancellationToken)
            .Select(result => new QdrantHit(result.Record.Title, result.Record.Genre, result.Score))
            .ToListAsync(cancellationToken);
    }
}
