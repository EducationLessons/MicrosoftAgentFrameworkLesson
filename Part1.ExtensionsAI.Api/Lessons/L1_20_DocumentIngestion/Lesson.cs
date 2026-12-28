using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class Lesson
{
    public static void AddLesson120(this WebApplicationBuilder builder)
    {
        // Lesson 1.17 registers the Qdrant store with our embedding generator.
        // The chunkers count tokens. Use the tokenizer of the embedding model, because that model reads the chunks.
        builder.Services.AddSingleton<Tokenizer>(TiktokenTokenizer.CreateForModel("text-embedding-3-small"));
    }

    public static void MapLesson120(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-20");

        ReadDocument.Map(lesson);
        SplitBySize.Map(lesson);
        SplitByHeaders.Map(lesson);
        IngestDocument.Map(lesson);
        SearchChunks.Map(lesson);
    }
}
