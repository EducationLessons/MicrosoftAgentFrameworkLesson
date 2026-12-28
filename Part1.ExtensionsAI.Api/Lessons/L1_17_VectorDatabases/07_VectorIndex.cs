using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_17_VectorDatabases;

public static class VectorIndex
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/create-vector-index", CreateAsync);
        lesson.MapGet("/search-with-vector-index", SearchAsync);
    }

    private static async Task<IResult> CreateAsync(LibraryContext library, CancellationToken cancellationToken)
    {
        // Vector indexes are a preview feature in SQL Server 2025. From now on the table is read-only.
        await library.Database.ExecuteSqlAsync($"ALTER DATABASE SCOPED CONFIGURATION SET PREVIEW_FEATURES = ON", cancellationToken);
        await library.Database.ExecuteSqlAsync($"DROP INDEX IF EXISTS IX_Books_Embedding ON Books", cancellationToken);
        await library.Database.ExecuteSqlAsync($"CREATE VECTOR INDEX IX_Books_Embedding ON Books(Embedding) WITH (METRIC = 'cosine')", cancellationToken);

        return Results.NoContent();
    }

    private static async Task<List<SqlServerHit>> SearchAsync(string query, LibraryContext library, [FromKeyedServices("embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator, CancellationToken cancellationToken)
    {
        var queryVector = new SqlVector<float>(await generator.GenerateVectorAsync(query, cancellationToken: cancellationToken));

        // EF Core sends queryVector as a parameter, not as text.
        return await library.Database.SqlQuery<SqlServerHit>(
            $"""
             SELECT book.Title, book.CopiesLeft, found.distance AS Distance
             FROM VECTOR_SEARCH(TABLE = Books AS book, COLUMN = Embedding, SIMILAR_TO = {queryVector}, METRIC = 'cosine', TOP_N = 3) AS found
             ORDER BY found.distance
             """).ToListAsync(cancellationToken);
    }
}
