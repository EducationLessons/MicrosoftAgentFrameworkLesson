using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class SaveToQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/save-to-qdrant", SaveAsync);
    }

    private static async Task<SaveToQdrantResponse> SaveAsync(VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // A collection is like a table. This call does nothing when it already exists.
        await books.EnsureCollectionExistsAsync(cancellationToken);

        BookRecord[] records =
        [
            .. SampleBooks.All.Select(book => new BookRecord
            {
                Id = (ulong)book.Id,
                Title = book.Title,
                Genre = book.Genre,
                Description = book.Description
            })
        ];

        // The store creates all vectors with one model call and saves the records. An existing key is replaced.
        await books.UpsertAsync(records, cancellationToken);

        return new SaveToQdrantResponse(books.Name, records.Length);
    }
}

public record SaveToQdrantResponse(string Collection, int SavedBooks);
