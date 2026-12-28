using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class ChangeInQdrant
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPut("/change-in-qdrant/{id}", ChangeAsync);
        lesson.MapDelete("/change-in-qdrant/{id}", DeleteAsync);
    }

    private static async Task<IResult> ChangeAsync(ulong id, string description, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Read one record by its key. This is a normal lookup, without a vector.
        BookRecord? book = await books.GetAsync(id, cancellationToken: cancellationToken);
        if (book is null)
        {
            return Results.NotFound();
        }

        // The same key replaces the record. The store also creates a new vector from the new text.
        book.Description = description;
        await books.UpsertAsync(book, cancellationToken);

        return Results.Ok(new ChangeInQdrantResponse(book.Id, book.Title, book.Description));
    }

    private static async Task<IResult> DeleteAsync(ulong id, VectorStoreCollection<ulong, BookRecord> books, CancellationToken cancellationToken)
    {
        // Removes the record and its vector. An unknown key is not an error.
        await books.DeleteAsync(id, cancellationToken);

        return Results.NoContent();
    }
}

public record ChangeInQdrantResponse(ulong Id, string Title, string Description);
