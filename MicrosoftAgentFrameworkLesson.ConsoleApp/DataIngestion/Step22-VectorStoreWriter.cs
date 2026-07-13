using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.VectorData;
using Microsoft.ML.Tokenizers;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step22: IngestionChunkWriter ve VectorStoreWriter
    // Islenen chunk'lar, sonradan geri getirilebilmesi (retrieval) icin bir
    // veri deposuna yazilir. VectorStoreWriter<T>, Microsoft.Extensions.VectorData
    // destekli TUM vector store'lara yazabilir: Qdrant, Azure SQL, CosmosDB,
    // MongoDB, ElasticSearch, SQLite, InMemory...
    //
    // Writer, embedding uretimini de otomatik yapar: vector store'a bir
    // IEmbeddingGenerator verildiginde her chunk icin embedding olusturulur.
    // Bu ornekte InMemoryVectorStore kullaniyoruz (kurulum gerektirmez).
    public static class Step22_VectorStoreWriterDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step22: VectorStoreWriter ======\n");

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
                new OpenAIClient(apiKey).GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

            // InMemory vector store: test/demo icin idealdir.
            using InMemoryVectorStore vectorStore = new(new InMemoryVectorStoreOptions
            {
                EmbeddingGenerator = embeddingGenerator
            });

            // dimensionCount: kullanilan embedding modelinin boyutu
            // (text-embedding-3-small -> 1536).
            using VectorStoreWriter<string> writer = new(
                vectorStore,
                dimensionCount: 1536,
                new VectorStoreWriterOptions { CollectionName = "smarthome" });

            // Dokumani oku, chunk'la ve yaz.
            IngestionDocumentReader reader = new MarkdownReader();
            var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data", "sample.md"));
            IngestionDocument document = await reader.ReadAsync(file, identifier: "sample-doc");

            IngestionChunkerOptions chunkerOptions = new(TiktokenTokenizer.CreateForModel("gpt-4o-mini"))
            {
                MaxTokensPerChunk = 300
            };
            IngestionChunker<string> chunker = new HeaderChunker(chunkerOptions);

            await writer.WriteAsync(chunker.ProcessAsync(document));

            Console.WriteLine("Chunk'lar embedding'leri ile birlikte vector store'a yazildi.\n");

            // Semantik arama: sorgu embedding'e cevrilir, en benzer chunk'lar bulunur.
            VectorStoreCollection<object, Dictionary<string, object?>> collection =
                writer.VectorStoreCollection;

            const string query = "Garanti suresi ne kadar?";
            Console.WriteLine($"Soru: {query}\n");

            await foreach (VectorSearchResult<Dictionary<string, object?>> result in
                collection.SearchAsync(query, top: 2))
            {
                Console.WriteLine($"Skor: {result.Score:F4}");
                Console.WriteLine($"Icerik: {result.Record["content"]}\n");
            }
        }
    }
}
