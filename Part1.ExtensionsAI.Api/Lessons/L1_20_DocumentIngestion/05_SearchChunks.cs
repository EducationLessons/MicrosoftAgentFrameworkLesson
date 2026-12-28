using Microsoft.Extensions.VectorData;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class SearchChunks
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-chunks", SearchAsync);
    }

    private static async Task<IResult> SearchAsync(string? query, VectorStore vectorStore, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Results.Problem("The 'query' parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        VectorStoreCollection<Guid, GuideChunk> chunks = vectorStore.GetCollection<Guid, GuideChunk>(GuideChunk.Collection);
        if (!await chunks.CollectionExistsAsync(cancellationToken))
        {
            return Results.Problem("There are no chunks yet. Call POST /1-20/ingest-document first.", statusCode: StatusCodes.Status409Conflict);
        }

        List<ChunkHit> hits = await chunks.SearchAsync(query, top: 2, cancellationToken: cancellationToken)
            .Select(result => new ChunkHit(result.Score, result.Record.Content, result.Record.Keywords))
            .ToListAsync(cancellationToken);

        return Results.Ok(hits);
    }
}

public record ChunkHit(double? Score, string Text, string[]? Keywords);
