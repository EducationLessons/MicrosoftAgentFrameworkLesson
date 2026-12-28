using Microsoft.Extensions.DataIngestion;
using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class SplitByHeaders
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/split-by-headers", SplitAsync);
    }

    private static async Task<List<HeaderChunk>> SplitAsync(Tokenizer tokenizer, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        IngestionDocument document = await new MarkdownReader().ReadAsync(SampleDocument.GetFile(environment), cancellationToken);

        // Starts a new chunk at every header. A longer section is split again. This chunker does not use OverlapTokens.
        var chunker = new HeaderChunker(new IngestionChunkerOptions(tokenizer) { MaxTokensPerChunk = 200 });

        // Context holds the headers above the text. They are also the first line of Content.
        return await chunker.ProcessAsync(document, cancellationToken)
            .Select(chunk => new HeaderChunk(tokenizer.CountTokens(chunk.Content), chunk.Context, chunk.Content))
            .ToListAsync(cancellationToken);
    }
}

public record HeaderChunk(int Tokens, string? Context, string Text);
