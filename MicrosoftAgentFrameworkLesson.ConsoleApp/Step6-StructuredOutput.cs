using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // StructuredOutput: Modelden düz metin yerine belirttiğimiz .NET tipine
    // (enum, record vb.) uyan yapılandırılmış yanıt (structured output) isteme
    // örneği. GetResponseAsync<T> uzantı metoduna tip argümanı geçilerek
    // yanıtın o tipe deserialize edilmesi sağlanır.
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/structured-output
    public static class StructuredOutputDemo
    {
        #region Yapılandırılmış Çıktı Tipleri
        // Modelin yorumları sınıflandıracağı duygu (sentiment) değerleri
        public enum Sentiment
        {
            Positive,
            Negative,
            Neutral
        }

        // Hem metin yanıtı hem de analiz edilen duygu değerini birlikte almak için record tipi
        public record SentimentRecord(string ResponseText, Sentiment ReviewSentiment);
        #endregion

        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            IChatClient chatClient = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            Console.WriteLine("====== Yapılandırılmış Çıktı (Structured Output) Örneği ======\n");
            #endregion

            #region Örnek 1: Tek Bir Yorumun Duygu Analizi (enum)
            string review = "I'm happy with the product!";
            var response = await chatClient.GetResponseAsync<Sentiment>(
                $"What's the sentiment of this review? {review}");

            Console.WriteLine($"Yorum: {review}");
            Console.WriteLine($"Duygu: {response.Result}\n");
            #endregion

            #region Örnek 2: Birden Fazla Yorumun Duygu Analizi
            string[] inputs =
            [
                "Best purchase ever!",
                "Returned it immediately.",
                "Hello",
                "It works as advertised.",
                "The packaging was damaged but otherwise okay."
            ];

            foreach (var input in inputs)
            {
                var response2 = await chatClient.GetResponseAsync<Sentiment>(
                    $"What's the sentiment of this review? {input}");
                Console.WriteLine($"Yorum: {input} | Duygu: {response2.Result}");
            }
            Console.WriteLine();
            #endregion

            #region Örnek 3: Metin Yanıtı + Duygu Değerini Birlikte Alma (record)
            var review3 = "This product worked okay.";
            var response3 = await chatClient.GetResponseAsync<SentimentRecord>(
                $"What's the sentiment of this review? {review3}");

            Console.WriteLine($"Yorum: {review3}");
            Console.WriteLine($"Yanıt metni: {response3.Result.ResponseText}");
            Console.WriteLine($"Duygu: {response3.Result.ReviewSentiment}");
            #endregion
        }
    }
}
