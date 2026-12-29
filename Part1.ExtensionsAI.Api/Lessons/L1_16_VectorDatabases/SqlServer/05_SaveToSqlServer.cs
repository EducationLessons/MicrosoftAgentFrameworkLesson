// Kitapları ve vektörlerini EF Core ile SQL Server 2025'e kaydeder.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.SqlServer;

public static class SaveToSqlServer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/save-to-sql-server", SaveAsync);
    }

    private async static Task<SaveToSqlServerResponse> SaveAsync(LibraryContext library, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        // Örnek için yeterli. Gerçek bir uygulama tablolarını migration'larla oluşturur.
        await library.Database.EnsureCreatedAsync(cancellationToken);

        // Vektör index'i olan tablo salt okunurdur, bu yüzden önce index'i kaldırın (bkz. VectorIndex).
        await library.Database.ExecuteSqlAsync($"DROP INDEX IF EXISTS IX_Books_Embedding ON Books", cancellationToken);
        await library.Books.ExecuteDeleteAsync(cancellationToken);

        // EF Core vektör oluşturmaz. Hepsini modelden tek çağrıda isteyin.
        IEnumerable<string> texts = SampleBooks.All.Select(book => $"{book.Title}. {book.Description}");
        GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts, cancellationToken: cancellationToken);

        library.Books.AddRange(SampleBooks.All.Zip(embeddings, (book, embedding) => new Book
        {
            Id = book.Id,
            Title = book.Title,
            Description = book.Description,
            CopiesLeft = book.CopiesLeft,
            Embedding = new SqlVector<float>(embedding.Vector)
        }));

        int savedBooks = await library.SaveChangesAsync(cancellationToken);

        return new SaveToSqlServerResponse(savedBooks);
    }
}

public record SaveToSqlServerResponse(int SavedBooks);
