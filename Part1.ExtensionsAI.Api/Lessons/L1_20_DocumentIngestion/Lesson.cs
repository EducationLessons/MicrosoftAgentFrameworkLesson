// Ders 1.20 (Belgeleri içeri alma ve bölme): tokenizer'ı kaydeder ve dersin endpoint'lerini /1-20 altında toplar.

using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_20_DocumentIngestion;

public static class Lesson
{
    public static void AddLesson120(this WebApplicationBuilder builder)
    {
        // Ders 1.17, Qdrant store'u embedding üreticimizle birlikte kaydeder.
        // Chunker'lar token sayar. Chunk'ları embedding modeli okuduğu için onun tokenizer'ını kullanın.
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
