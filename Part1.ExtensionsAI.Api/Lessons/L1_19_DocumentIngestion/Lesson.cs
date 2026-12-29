// Ders 1.19 (Belgeleri içeri alma ve bölme): tokenizer'ı kaydeder ve dersin endpoint'lerini /1-19 altında toplar.

using Microsoft.ML.Tokenizers;
using Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Ingestion;
using Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion.Splitting;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentIngestion;

public static class Lesson
{
    public static void AddLesson119(this WebApplicationBuilder builder)
    {
        // Ders 1.16, Qdrant store'u embedding üreticimizle birlikte kaydeder.
        // Chunker'lar token sayar. Chunk'ları embedding modeli okuduğu için onun tokenizer'ını kullanın.
        builder.Services.AddSingleton<Tokenizer>(TiktokenTokenizer.CreateForModel("text-embedding-3-small"));
    }

    public static void MapLesson119(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-19");

        ReadDocument.Map(lesson);
        SplitBySize.Map(lesson);
        SplitByHeaders.Map(lesson);
        IngestDocument.Map(lesson);
        SearchChunks.Map(lesson);
    }
}
