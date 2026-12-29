// Qdrant'taki bir kaydı anahtarıyla okur, günceller ve siler.

using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.Qdrant;

public static class ChangeInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPut("/change-in-qdrant/{id}", ChangeAsync);
        lesson.MapDelete("/change-in-qdrant/{id}", DeleteAsync);
    }

    private async static Task<IResult> ChangeAsync(ulong id, string description, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Bir kaydı anahtarıyla oku. Bu, vektör kullanmayan normal bir okumadır.
        BookRecord? book = await books.GetAsync(id, cancellationToken: cancellationToken);
        if (book is null)
        {
            return Results.NotFound();
        }

        // Aynı anahtar kaydın yerine geçer. Store, yeni metinden yeni bir vektör de oluşturur.
        book.Description = description;
        await books.UpsertAsync(book, cancellationToken);

        return Results.Ok(new ChangeInQdrantResponse(book.Id, book.Title, book.Description));
    }

    private async static Task<IResult> DeleteAsync(ulong id, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Kaydı ve vektörünü siler. Bilinmeyen bir anahtar hata değildir.
        await books.DeleteAsync(id, cancellationToken);

        return Results.NoContent();
    }
}

public record ChangeInQdrantResponse(ulong Id, string Title, string Description);
