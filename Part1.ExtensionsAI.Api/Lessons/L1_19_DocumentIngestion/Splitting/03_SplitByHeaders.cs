// Belgeyi başlıklarına göre chunk'lara böler ve her chunk'ın hangi başlığa ait olduğunu korur.

using Microsoft.Extensions.DataIngestion;
using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Splitting;

public static class SplitByHeaders
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/split-by-headers", SplitAsync);
    }

    private async static Task<List<HeaderChunk>> SplitAsync(Tokenizer tokenizer, IHostEnvironment environment, CancellationToken cancellationToken)
    {
        IngestionDocument document = await new MarkdownReader().ReadAsync(SampleDocument.GetFile(environment), cancellationToken);

        // Her başlıkta yeni bir chunk başlatır. Daha uzun bölüm yeniden bölünür. Bu chunker OverlapTokens kullanmaz.
        var chunker = new HeaderChunker(new IngestionChunkerOptions(tokenizer) { MaxTokensPerChunk = 200 });

        // Context, metnin üstündeki başlıkları tutar. Bunlar Content'in de ilk satırıdır.
        return await chunker.ProcessAsync(document, cancellationToken)
            .Select(chunk => new HeaderChunk(tokenizer.CountTokens(chunk.Content), chunk.Context, chunk.Content))
            .ToListAsync(cancellationToken);
    }
}

public record HeaderChunk(int Tokens, string? Context, string Text);
