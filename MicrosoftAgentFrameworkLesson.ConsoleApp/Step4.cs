using System.ComponentModel;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // FunctionInvokingChatClient: Modelin fonksiyon çağırma isteğini otomatik
    // olarak yakalayıp ilgili .NET metodunu çalıştıran ve sonucu tekrar modele
    // gönderen IChatClient sarmalayıcısı. "UseFunctionInvocation()" ile
    // pipeline'a eklenir; manuel tool-calling döngüsü yazmaya gerek kalmaz.
    public static class FunctionInvokingChatClientDemo
    {
        #region Model Tarafından Çağrılacak Fonksiyon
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

            Console.WriteLine("====== FunctionInvokingChatClient (Otomatik Çağırma) Örneği ======\n");
            #endregion

            #region Örnek: FunctionInvokingChatClient ile Otomatik Tool-Calling
            IChatClient autoInvokingClient = client
                .AsBuilder()
                .UseFunctionInvocation()
                .Build();

            AIFunction weatherFunction = AIFunctionFactory.Create(
                GetWeather,
                name: "get_weather",
                description: "Belirtilen şehir için güncel hava durumunu döndürür.");

            ChatOptions options = new() { Tools = [weatherFunction] };

            var streamingResponse = autoInvokingClient.GetStreamingResponseAsync(
                "İstanbul'da hava nasıl?", options);
            await foreach (var update in streamingResponse)
            {
                Console.Write(update);
            }
            Console.WriteLine();
            #endregion
        }
    }
}
