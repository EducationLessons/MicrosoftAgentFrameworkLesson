// IImageGenerator henüz deneysel (experimental) olduğu için MEAI001 uyarısını kapatıyoruz.
#pragma warning disable MEAI001

using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // ImageGeneration: Microsoft.Extensions.AI'nin IImageGenerator soyutlaması üzerinden
    // resim üreten örnek. IChatClient'ta olduğu gibi, sağlayıcıdan (OpenAI dall-e-3)
    // bağımsız bir arayüz kullanılır; sağlayıcı değişse de kod aynı kalır.
    public static class ImageGenerationDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            // OpenAI ImageClient -> IImageGenerator (Microsoft.Extensions.AI soyutlaması)
            IImageGenerator imageGenerator = new OpenAIClient(apiKey)
                .GetImageClient("dall-e-3")
                .AsIImageGenerator();

            Console.WriteLine("====== Resim Üretme (Image Generation) Örneği ======\n");
            #endregion

            #region Örnek: Prompt'tan Resim Üretme ve Diske Kaydetme
            const string prompt = "İstanbul Boğazı üzerinde gün batımında uçan bir sıcak hava balonu, " +
                                  "suluboya tarzında, sıcak renkler";

            ImageGenerationOptions options = new()
            {
                ImageSize = new System.Drawing.Size(1024, 1024),
                MediaType = "image/png"
            };

            Console.WriteLine($"Prompt: {prompt}\n");
            Console.WriteLine("Resim üretiliyor, lütfen bekleyin...\n");

            ImageGenerationResponse response = await imageGenerator.GenerateAsync(
                new ImageGenerationRequest { Prompt = prompt }, options);

            // Yanıttaki içerikler AIContent olarak döner: DataContent (byte) veya UriContent (URL)
            byte[]? imageBytes = null;
            foreach (var content in response.Contents)
            {
                if (content is DataContent data)
                {
                    imageBytes = data.Data.ToArray();
                    var filePath = Path.Combine(Environment.CurrentDirectory,
                        $"generated_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                    await File.WriteAllBytesAsync(filePath, imageBytes);
                    Console.WriteLine($"Resim kaydedildi: {filePath}");
                }
                else if (content is UriContent uri)
                {
                    Console.WriteLine($"Resim URL'i: {uri.Uri}");
                }
            }
            #endregion

            #region Örnek: Üretilen Resmi Analiz Etme (TextContent + DataContent)
            // Multimodal mesaj: aynı ChatMessage içinde metin (TextContent) ve
            // resim (DataContent) birlikte gönderilir. Eski önizleme sürümlerindeki
            // ImageContent sınıfının güncel karşılığı DataContent'tır.
            if (imageBytes is not null)
            {
                IChatClient chatClient = new OpenAIClient(apiKey)
                    .GetChatClient("gpt-4o-mini")
                    .AsIChatClient();

                var messages = new List<ChatMessage>
                {
                    new(ChatRole.User, new List<AIContent>
                    {
                        new TextContent("Bu resimde ne görüyorsun? Kısaca Türkçe anlat."),
                        new DataContent(imageBytes, "image/png")
                    })
                };

                Console.WriteLine("\nResim analiz ediliyor...\n");
                ChatResponse analysis = await chatClient.GetResponseAsync(messages);
                Console.WriteLine($"Analiz: {analysis.Text}");
            }
            #endregion
        }
    }
}
