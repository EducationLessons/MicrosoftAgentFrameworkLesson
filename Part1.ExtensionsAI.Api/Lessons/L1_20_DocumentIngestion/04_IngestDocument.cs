using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class IngestDocument
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/ingest-document", IngestAsync);
    }

    private static async Task<IResult> IngestAsync(VectorStore vectorStore, IChatClient chatClient, Tokenizer tokenizer, IHostEnvironment environment, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        var chunker = new HeaderChunker(new IngestionChunkerOptions(tokenizer) { MaxTokensPerChunk = 200 });

        // Optional: the model adds up to three keywords to each chunk. Without a logger, a failed call stays invisible.
        // The default sends 20 chunks in one call. Our model then returned one answer for all of them, so send one by one.
        var enricherOptions = new EnricherOptions(chatClient) { BatchSize = 1, LoggerFactory = loggerFactory };
        var keywords = new KeywordEnricher(enricherOptions, predefinedKeywords: [], maxKeywords: 3);

        // Saves the chunks. The store creates a vector with 1,536 numbers for each one.
        var writer = new VectorStoreWriter<string>(vectorStore, dimensionCount: 1536, new VectorStoreWriterOptions { CollectionName = GuideChunk.Collection });

        // ServiceDefaults already exports traces from the source named after the application.
        using var pipeline = new IngestionPipeline<string>(
            new MarkdownReader(), chunker, writer, new IngestionPipelineOptions { ActivitySourceName = environment.ApplicationName }, loggerFactory)
        {
            ChunkProcessors = { keywords }
        };

        // The pipeline returns one result per file. A file that fails does not throw, so check Succeeded.
        IngestionResult result = await pipeline.ProcessAsync([SampleDocument.GetFile(environment)], cancellationToken).SingleAsync(cancellationToken);

        return result.Succeeded
            ? Results.Ok(new IngestDocumentResponse(GuideChunk.Collection, Path.GetFileName(result.DocumentId)))
            : Results.Problem("The document was not saved. The log of the API shows why.", statusCode: StatusCodes.Status500InternalServerError);
    }
}

public record IngestDocumentResponse(string Collection, string Document);
