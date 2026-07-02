using System.ComponentModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    public static class FunctionCallingDemo
    {
        #region Model Tarafından Çağrılacak Fonksiyon
        // Modelin çağırabileceği basit bir .NET metodu.
        [Description("Belirtilen şehir için güncel hava durumunu döndürür.")]
        private static string GetWeather([Description("Hava durumu öğrenilecek şehir adı")] string city)
            => $"{city}: 22°C, güneşli";
        #endregion

        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            Console.WriteLine("====== Fonksiyon Çağırma (Function Calling) Örnekleri ======\n");
            #endregion

            #region Örnek 1: AIFunctionFactory ile Fonksiyon Oluşturma
            // Bir .NET metodunu AIFunction'a dönüştürür.
            Console.WriteLine("--- Örnek 1: AIFunctionFactory ---");
            AIFunction weatherFunction = AIFunctionFactory.Create(
                GetWeather,
                name: "get_weather",
                description: "Belirtilen şehir için güncel hava durumunu döndürür.");

            Console.WriteLine($"İsim     : {weatherFunction.Name}");
            Console.WriteLine($"Açıklama : {weatherFunction.Description}");
            Console.WriteLine($"Şema     : {weatherFunction.JsonSchema}");
            Console.WriteLine();
            #endregion

            #region Örnek 2: AIFunction ile Manuel Çağırma
            // Fonksiyonu modelden bağımsız olarak, doğrudan kendimiz çağırabiliriz.
            Console.WriteLine("--- Örnek 2: AIFunction (Manuel Çağırma) ---");
            object? manualResult = await weatherFunction.InvokeAsync(new AIFunctionArguments
            {
                { "city", "İstanbul" }
            });
            Console.WriteLine($"Sonuç: {manualResult}");
            Console.WriteLine();
            #endregion

            #region Örnek 3: Manuel Tool-Calling (FunctionInvokingChatClient Kullanmadan)
            // Modelin isteğini "FunctionCallContent" olarak kendimiz okuyup
            // fonksiyonu biz çalıştırıyor, sonucu "FunctionResultContent" ile
            // tekrar modele kendimiz gönderiyoruz.
            // (Otomatik çağıran FunctionInvokingChatClient örneği ayrı bir
            // ders olarak Step4.cs / FunctionInvokingChatClientDemo içindedir.)
            Console.WriteLine("--- Örnek 3: Manuel Tool-Calling (FunctionInvokingChatClient YOK) ---");

            var options = new ChatOptions { Tools = [weatherFunction] };
            List<ChatMessage> history = [new(ChatRole.User, "İstanbul'da hava nasıl?")];

            // Soru: modele bir kere soruyoruz.
            ChatResponse response = await client.GetResponseAsync(history, options);
            history.AddMessages(response);

            FunctionCallContent? call = response.Messages
                .SelectMany(m => m.Contents)
                .OfType<FunctionCallContent>()
                .FirstOrDefault();

            if (call is not null)
            {
                Console.WriteLine($"[Model '{call.Name}' fonksiyonunu çağırmak istiyor]");

                object? result = await weatherFunction.InvokeAsync(new AIFunctionArguments(call.Arguments));
                history.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));

                // Cevap: sonucu modele geri gönderip son yanıtı alıyoruz.
                response = await client.GetResponseAsync(history, options);
            }

            Console.WriteLine($"C: {response.Text}");
            #endregion
        }
    }
}
