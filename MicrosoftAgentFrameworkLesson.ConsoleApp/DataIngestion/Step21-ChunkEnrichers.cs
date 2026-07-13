using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.Logging;
using Microsoft.ML.Tokenizers;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step21: Chunk Isleyicileri / Zenginlestiriciler (IngestionChunkProcessor)
    // Dokuman chunk'lara bolundukten SONRA her chunk uzerinde calisan islemcilerdir.
    // LLM (Microsoft.Extensions.AI) kullanarak chunk'lari zenginlestirirler:
    //
    // 1. SummaryEnricher        -> Her chunk icin otomatik ozet uretir.
    // 2. SentimentEnricher      -> Duygu analizi yapar (positive/negative/neutral).
    // 3. KeywordEnricher        -> Anahtar kelimeleri cikarir.
    // 4. ClassificationEnricher -> Onceden tanimli kategorilere gore siniflandirir.
    //
    // Uretilen degerler chunk'in Metadata sozlugune eklenir ve vector store'a
    // birlikte yazilarak arama/filtreleme kalitesini artirir.
    public static class Step21_ChunkEnrichersDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step21: Chunk Zenginlestiricileri ======\n");

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient chatClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            using ILoggerFactory loggerFactory =
                LoggerFactory.Create(builder => builder.AddSimpleConsole());

            EnricherOptions enricherOptions = new(chatClient)
            {
                LoggerFactory = loggerFactory
            };

            // Zenginlestiricileri olustur.
            IngestionChunkProcessor<string> summaryEnricher = new SummaryEnricher(enricherOptions);
            IngestionChunkProcessor<string> sentimentEnricher = new SentimentEnricher(enricherOptions);
            IngestionChunkProcessor<string> keywordEnricher = new KeywordEnricher(
                enricherOptions,
                predefinedKeywords: ["akilli ev", "aydinlatma", "guvenlik", "enerji", "garanti"]);
            IngestionChunkProcessor<string> classificationEnricher = new ClassificationEnricher(
                enricherOptions,
                ["kurulum", "guvenlik", "enerji", "garanti", "diger"]);

            // Dokumani oku ve chunk'la.
            IngestionDocumentReader reader = new MarkdownReader();
            var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data", "sample.md"));
            IngestionDocument document = await reader.ReadAsync(file, identifier: "sample-doc");

            IngestionChunkerOptions chunkerOptions = new(TiktokenTokenizer.CreateForModel("gpt-4o-mini"))
            {
                MaxTokensPerChunk = 300
            };
            IngestionChunker<string> chunker = new HeaderChunker(chunkerOptions);

            IAsyncEnumerable<IngestionChunk<string>> chunks = chunker.ProcessAsync(document);

            // Zenginlestiricileri zincirle: her processor onceki ciktiyi girdi olarak alir.
            chunks = summaryEnricher.ProcessAsync(chunks);
            chunks = sentimentEnricher.ProcessAsync(chunks);
            chunks = keywordEnricher.ProcessAsync(chunks);
            chunks = classificationEnricher.ProcessAsync(chunks);

            await foreach (IngestionChunk<string> chunk in chunks)
            {
                string preview = chunk.Content.Length > 50
                    ? chunk.Content[..50] + "..."
                    : chunk.Content;

                Console.WriteLine($"Chunk: {preview.ReplaceLineEndings(" ")}");

                foreach (var (key, value) in chunk.Metadata)
                {
                    Console.WriteLine($"   {key}: {value}");
                }

                Console.WriteLine();
            }
        }
    }
}
