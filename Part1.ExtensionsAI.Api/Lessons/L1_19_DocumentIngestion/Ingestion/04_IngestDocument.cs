// Okuma, bölme, anahtar kelime ekleme ve kaydetme adımlarını tek bir ingestion pipeline'ında birleştirir.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Ingestion;

public static class IngestDocument
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/ingest-document", IngestAsync);
    }

    private async static Task<IResult> IngestAsync(VectorStore vectorStore, IChatClient chatClient, Tokenizer tokenizer, IHostEnvironment environment, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        var chunker = new HeaderChunker(new IngestionChunkerOptions(tokenizer) { MaxTokensPerChunk = 200 });

        // İsteğe bağlı: model her chunk'a en fazla üç anahtar kelime ekler. Logger olmadan başarısız bir çağrı fark edilmez.
        // Varsayılan, tek çağrıda 20 chunk gönderir. Modelimiz o durumda hepsi için tek cevap döndürdü, bu yüzden tek tek gönderin.
        var enricherOptions = new EnricherOptions(chatClient) { BatchSize = 1, LoggerFactory = loggerFactory };
        var keywords = new KeywordEnricher(enricherOptions, predefinedKeywords: [], maxKeywords: 3);

        // Chunk'ları kaydeder. Store her biri için 1,536 sayılık bir vektör oluşturur.
        var writer = new VectorStoreWriter<string>(vectorStore, dimensionCount: 1536, new VectorStoreWriterOptions { CollectionName = GuideChunk.Collection });

        // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
        using var pipeline = new IngestionPipeline<string>(
            new MarkdownReader(), chunker, writer, new IngestionPipelineOptions { ActivitySourceName = environment.ApplicationName }, loggerFactory)
        {
            ChunkProcessors = { keywords }
        };

        // Pipeline dosya başına bir sonuç döndürür. Başarısız olan dosya exception fırlatmaz, bu yüzden Succeeded'ı kontrol edin.
        IngestionResult result = await pipeline.ProcessAsync([SampleDocument.GetFile(environment)], cancellationToken).SingleAsync(cancellationToken);

        return result.Succeeded
            ? Results.Ok(new IngestDocumentResponse(GuideChunk.Collection, Path.GetFileName(result.DocumentId)))
            : Results.Problem("Belge kaydedilmedi. Nedeni API'nin log'unda yazıyor.", statusCode: StatusCodes.Status500InternalServerError);
    }
}

public record IngestDocumentResponse(string Collection, string Document);
