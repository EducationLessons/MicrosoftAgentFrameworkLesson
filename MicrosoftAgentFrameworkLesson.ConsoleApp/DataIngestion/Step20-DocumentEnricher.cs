using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.Logging;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step20: Dokuman Isleyicileri (IngestionDocumentProcessor)
    // Dokuman seviyesinde calisan donusumlerdir; dokuman chunk'lara bolunmeden
    // ONCE uygulanir. Kutuphanedeki hazir isleyici:
    //
    // - ImageAlternativeTextEnricher: Dokumandaki resimler icin LLM kullanarak
    //   aciklayici alternatif metin (alt text) uretir. Bu, hem erisilebilirligi
    //   artirir hem de resimlerin anlamsal olarak aranabilir olmasini saglar.
    //
    // IngestionDocumentProcessor soyut sinifindan tureterek kendi
    // isleyicinizi de yazabilirsiniz.
    public static class Step20_DocumentEnricherDemo
    {
        public static async Task RunAsync()
        {
            Console.WriteLine("====== Step20: Dokuman Isleyicileri ======\n");

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient chatClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            using ILoggerFactory loggerFactory =
                LoggerFactory.Create(builder => builder.AddSimpleConsole());

            // EnricherOptions tum enricher'larin ortak yapilandirmasidir.
            // Enricher hatalari "best-effort" oldugu icin pipeline'i durdurmaz;
            // LoggerFactory ile bu hatalar loglanir.
            EnricherOptions enricherOptions = new(chatClient)
            {
                LoggerFactory = loggerFactory
            };

            IngestionDocumentProcessor imageAltTextEnricher =
                new ImageAlternativeTextEnricher(enricherOptions);

            IngestionDocumentReader reader = new MarkdownReader();
            var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "DataIngestion", "data", "sample.md"));
            IngestionDocument document = await reader.ReadAsync(file, identifier: "sample-doc");

            // Isleyici, dokumani alip zenginlestirilmis yeni bir dokuman dondurur.
            // (Ornek dokumanda resim yok; resim iceren dokumanlarda her resim icin
            // LLM tarafindan alt text uretilir.)
            IngestionDocument enriched = await imageAltTextEnricher.ProcessAsync(document);

            Console.WriteLine($"Islenen dokuman: {enriched.Identifier}");
            Console.WriteLine("Resim iceren dokumanlarda her <img> elemani icin alt text uretilir.");
        }
    }
}
