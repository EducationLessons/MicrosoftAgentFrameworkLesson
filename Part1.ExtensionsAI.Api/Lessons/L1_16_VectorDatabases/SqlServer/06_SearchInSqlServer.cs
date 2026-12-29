// SQL Server'da vektör mesafesine göre arama yapar ve bunu normal bir Where filtresiyle birleştirir.

using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_16_VectorDatabases.SqlServer;

public static class SearchInSqlServer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-in-sql-server", SearchAsync);
    }

    private async static Task<IResult> SearchAsync(string? query, LibraryContext library, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken, bool onlyAvailable = false)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.Problem("'query' parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Kitaplar için kullanılan modelin aynısını kullanın.
        var queryVector = new SqlVector<float>(await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken));

        IQueryable<Book> books = library.Books;
        if (onlyAvailable)
        {
            books = books.Where(book => book.CopiesLeft > 0);
        }

        // Küçük mesafe benzer metin demektir, bu yüzden en küçük mesafe başta gelir.
        IQueryable<SqlServerHit> closestBooks = books
            .OrderBy(book => EF.Functions.VectorDistance("cosine", book.Embedding, queryVector))
            .Take(3)
            .Select(book => new SqlServerHit(book.Title, book.CopiesLeft, EF.Functions.VectorDistance("cosine", book.Embedding, queryVector)));

        return Results.Ok(await closestBooks.ToListAsync(cancellationToken));
    }
}

public record SqlServerHit(string Title, int CopiesLeft, double Distance);
