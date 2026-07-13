using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step23: IngestionPipeline<T> - Uctan Uca Pipeline
    // Tum yapi taslarini (reader, processor, chunker, writer) tek bir is akisinda
    // birlestirir ve boilerplate kodu ortadan kaldirir:
    //
    //   Reader -> DocumentProcessors -> Chunker -> ChunkProcessors -> Writer
    //
    // ProcessAsync, IAsyncEnumerable<IngestionResult> dondurur: tek bir dokumanin
    // hatasi tum pipeline'i durdurmaz (partial success). Hatalari ele almak
    // (retry, ilk hatada durma vb.) cagirana birakilmistir.
    public static class Step23_FullPipelineDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step23: Uctan Uca IngestionPipeline ======\n");

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            var openAIClient = new OpenAIClient(apiKey);

            IChatClient chatClient = openAIClient.GetChatClient("gpt-4o-mini").AsIChatClient();

            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
                openAIClient.GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

            using ILoggerFactory loggerFactory =
                LoggerFactory.Create(builder => builder.AddSimpleConsole());

            // 1) Reader
            IngestionDocumentReader reader = new MarkdownReader();

            // 2) Document processor (resimlere alt text)
            EnricherOptions enricherOptions = new(chatClient) { LoggerFactory = loggerFactory };
            IngestionDocumentProcessor imageAltTextEnricher = new ImageAlternativeTextEnricher(enricherOptions);

            // 3) Chunker (anlamsal benzerlik tabanli)
            IngestionChunkerOptions chunkerOptions = new(TiktokenTokenizer.CreateForModel("gpt-4o-mini"))
            {
                MaxTokensPerChunk = 300,
                OverlapTokens = 0
            };
            IngestionChunker<string> chunker = new SemanticSimilarityChunker(embeddingGenerator, chunkerOptions);

            // 4) Chunk processor (ozet)
            IngestionChunkProcessor<string> summaryEnricher = new SummaryEnricher(enricherOptions);

            // 5) Writer (InMemory vector store + otomatik embedding)
            using InMemoryVectorStore vectorStore = new(new InMemoryVectorStoreOptions
            {
                EmbeddingGenerator = embeddingGenerator
            });
            using VectorStoreWriter<string> writer = new(
                vectorStore,
                dimensionCount: 1536,
                new VectorStoreWriterOptions { CollectionName = "pipeline" });

            // 6) Pipeline'i olustur ve klasordeki tum .md dosyalarini isle.
            using IngestionPipeline<string> pipeline = new(reader, chunker, writer, loggerFactory: loggerFactory)
            {
                DocumentProcessors = { imageAltTextEnricher },
                ChunkProcessors = { summaryEnricher }
            };

            var dataDirectory = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data"));

            await foreach (IngestionResult result in pipeline.ProcessAsync(dataDirectory, searchPattern: "*.md"))
            {
                Console.WriteLine($"Dokuman '{result.DocumentId}' islendi. Basarili: {result.Succeeded}");
            }

            // 7) Interaktif semantik arama
            VectorStoreCollection<object, Dictionary<string, object?>> collection = writer.VectorStoreCollection;

            while (true)
            {
                Console.Write("\nSorunuzu girin ('exit' ile cikin): ");
                string? question = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(question) || question == "exit")
                {
                    break;
                }

                await foreach (VectorSearchResult<Dictionary<string, object?>> result in
                    collection.SearchAsync(question, top: 2))
                {
                    Console.WriteLine($"\nSkor: {result.Score:F4}");
                    Console.WriteLine($"Icerik: {result.Record["content"]}");
                }
            }
        }
    }
}
