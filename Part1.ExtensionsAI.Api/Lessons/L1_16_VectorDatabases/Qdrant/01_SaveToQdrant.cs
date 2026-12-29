// Kitapları vektörleriyle birlikte Qdrant vektör veritabanına kaydeder.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.Qdrant;

public static class SaveToQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/save-to-qdrant", SaveAsync);
    }

    private async static Task<SaveToQdrantResponse> SaveAsync(VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Collection bir tablo gibidir. Zaten varsa bu çağrı hiçbir şey yapmaz.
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

        // Store tüm vektörleri tek model çağrısıyla oluşturur ve kayıtları saklar. Var olan bir anahtarın kaydı değiştirilir.
        await books.UpsertAsync(records, cancellationToken);

        return new SaveToQdrantResponse(books.Name, records.Length);
    }
}

public record SaveToQdrantResponse(string Collection, int SavedBooks);
