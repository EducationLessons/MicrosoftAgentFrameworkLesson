using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.ML.Tokenizers;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step19: Chunking (Parcalama) Stratejileri
    // Dokumanlar, RAG senaryolarinda verimli aranabilmesi icin "chunk" adi verilen
    // kucuk parcalara bolunur. Kutuphane, Microsoft.ML.Tokenizers uzerine kurulu
    // birden fazla strateji sunar:
    //
    // 1. HeaderChunker            -> Basliklara (#, ##) gore boler, baslik hiyerarsisini korur.
    // 2. SectionChunker           -> Bolumlere (ornegin sayfalara) gore boler.
    // 3. SemanticSimilarityChunker -> Cumleler arasi anlamsal benzerlige (embedding) gore boler;
    //                                 birbiriyle ilgili icerik ayni chunk'ta kalir.
    public static class Step19_ChunkingDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step19: Chunking Stratejileri ======\n");

            IngestionDocumentReader reader = new MarkdownReader();
            var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data", "sample.md"));
            IngestionDocument document = await reader.ReadAsync(file, identifier: "sample-doc");

            // Tokenizer, chunk boyutunun token cinsinden hesaplanmasini saglar.
            Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o-mini");

            IngestionChunkerOptions options = new(tokenizer)
            {
                MaxTokensPerChunk = 200, // Ornek icin kucuk tutuldu.
                OverlapTokens = 0        // Chunk'lar arasi ortusme (context kaybini azaltir).
            };

            // --- 1) HeaderChunker: basliklara gore boler ---
            IngestionChunker<string> headerChunker = new HeaderChunker(options);
            await PrintChunksAsync("HeaderChunker", headerChunker, document);

            // --- 2) SectionChunker: bolumlere gore boler ---
            IngestionChunker<string> sectionChunker = new SectionChunker(options);
            await PrintChunksAsync("SectionChunker", sectionChunker, document);

            // --- 3) SemanticSimilarityChunker: anlamsal benzerlige gore boler ---
            // Embedding uretimi gerektirdigi icin bir IEmbeddingGenerator'a ihtiyac duyar.
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
                new OpenAIClient(apiKey).GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

            IngestionChunker<string> semanticChunker = new SemanticSimilarityChunker(embeddingGenerator, options);
            await PrintChunksAsync("SemanticSimilarityChunker", semanticChunker, document);
        }

        private static async Task PrintChunksAsync(
            string name,
            IngestionChunker<string> chunker,
            IngestionDocument document)
        {
            Console.WriteLine($"--- {name} ---");

            int index = 0;
            await foreach (IngestionChunk<string> chunk in chunker.ProcessAsync(document))
            {
                string preview = chunk.Content.Length > 70
                    ? chunk.Content[..70] + "..."
                    : chunk.Content;

                Console.WriteLine($"  Chunk {++index}: {preview.ReplaceLineEndings(" ")}");
            }

            Console.WriteLine();
        }
    }
}
