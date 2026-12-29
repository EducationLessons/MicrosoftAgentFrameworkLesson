// Belgeyi, token sayısına göre örtüşen chunk'lara böler.

using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Splitting;

public static class SplitBySize
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/split-by-size", SplitAsync);
    }

    private async static Task<IResult> SplitAsync(int size, int overlap, Tokenizer tokenizer, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        if (size < 1 || overlap < 0 || overlap >= size)
        {
            return Results.Problem("Boyut en az 1 olmalı, örtüşme de boyuttan küçük olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        IngestionDocument document = await new MarkdownReader().ReadAsync(SampleDocument.GetFile(environment), cancellationToken);

        // Her chunk'ı boyut sınırına kadar doldurur, sonrakine bir önceki chunk'ın son token'larıyla başlar.
        var chunker = new DocumentTokenChunker(new IngestionChunkerOptions(tokenizer)
        {
            MaxTokensPerChunk = size,
            OverlapTokens = overlap
        });

        List<SizeChunk> chunks = await chunker.ProcessAsync(document, cancellationToken)
            .Select(chunk => new SizeChunk(tokenizer.CountTokens(chunk.Content), chunk.Content))
            .ToListAsync(cancellationToken);

        return Results.Ok(new SplitBySizeResponse(chunks.Count, chunks.Sum(chunk => chunk.Tokens), chunks));
    }
}

public record SplitBySizeResponse(int ChunkCount, int TotalTokens, List<SizeChunk> Chunks);

public record SizeChunk(int Tokens, string Text);
