using OpenAI;
using OpenAI.Images;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // ImageGeneration: OpenAI'nin görsel üretim modelini (dall-e-3) kullanarak
    // verilen metin açıklamasından (prompt) resim üreten örnek. Üretilen resim
    // hem URL olarak hem de byte dizisi olarak alınıp diske kaydedilebilir.
    public static class ImageGenerationDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            ImageClient imageClient = new OpenAIClient(apiKey)
                .GetImageClient("dall-e-3");

            Console.WriteLine("====== Resim Üretme (Image Generation) Örneği ======\n");
            #endregion

            #region Örnek: Prompt'tan Resim Üretme ve Diske Kaydetme
            const string prompt = "İstanbul Boğazı üzerinde gün batımında uçan bir sıcak hava balonu, " +
                                  "suluboya tarzında, sıcak renkler";

            ImageGenerationOptions options = new()
            {
                Size = GeneratedImageSize.W1024xH1024,
                Quality = GeneratedImageQuality.Standard,
                ResponseFormat = GeneratedImageFormat.Bytes // Resmi doğrudan byte olarak al
            };

            Console.WriteLine($"Prompt: {prompt}\n");
            Console.WriteLine("Resim üretiliyor, lütfen bekleyin...\n");

            GeneratedImage image = await imageClient.GenerateImageAsync(prompt, options);

            // Byte dizisini diske kaydet
            var filePath = Path.Combine(Environment.CurrentDirectory, $"generated_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            await File.WriteAllBytesAsync(filePath, image.ImageBytes.ToArray());

            Console.WriteLine($"Resim kaydedildi: {filePath}");

            // dall-e-3 modeli, prompt'u kendi içinde zenginleştirir; nihai prompt'u da döndürür
            if (!string.IsNullOrEmpty(image.RevisedPrompt))
            {
                Console.WriteLine($"\nModelin revize ettiği prompt:\n{image.RevisedPrompt}");
            }
            #endregion
        }
    }
}
