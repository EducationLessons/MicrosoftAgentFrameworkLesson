using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // FunctionInvokingChatClient.CurrentContext: Fonksiyon çağrısı sırasında
    // mevcut invocation'a ait durumu (mesajlar, ChatOptions, hangi fonksiyonun
    // çağrıldığı vb.) yayınlar. ChatOptions.AdditionalProperties'e istediğimiz
    // veriyi ekleyip, AIFunction içinden CurrentContext.Options.AdditionalProperties
    // üzerinden bu veriye erişebiliriz. Böylece fonksiyona, modelin ürettiği
    // argümanlar dışında "bant dışı" (out-of-band) veri taşınabilir.
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.ai.functioninvokingchatclient.currentcontext
    public static class CurrentContextDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum

            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            // FunctionInvokingChatClient ile sarmalanmış IChatClient
            FunctionInvokingChatClient client = new FunctionInvokingChatClient(
                new OpenAIClient(apiKey)
                    .GetChatClient("gpt-4o-mini")
                    .AsIChatClient());

            Console.WriteLine("====== FunctionInvokingChatClient.CurrentContext Örneği ======\n");

            #endregion

            #region Örnek: AdditionalProperties Üzerinden Fonksiyona Veri Taşıma

            AIFunction getWeather = AIFunctionFactory.Create(() =>
                {
                    // Model argüman üretmek yerine, veriyi ChatOptions.AdditionalProperties
                    // sözlüğünden okuyoruz (CurrentContext o anki invocation bilgisini taşır).
                    AdditionalPropertiesDictionary props =
                        FunctionInvokingChatClient.CurrentContext!.Options!.AdditionalProperties!;

                    string location = props["location"]!.ToString()!;
                    string units = props["units"]!.ToString()!;

                    // CurrentContext üzerinden ayrıca invocation detaylarına da erişilebilir
                    Console.WriteLine(
                        $"[Fonksiyon çağrıldı] Iteration: {FunctionInvokingChatClient.CurrentContext.Iteration}, " +
                        $"Fonksiyon: {FunctionInvokingChatClient.CurrentContext.Function.Name}");

                    return $"Weather in {location}: 35°{units}";
                },
                name: "get_weather",
                description: "Güncel hava durumunu döndürür.");

            var chatOptions = new ChatOptions
            {
                Tools = [getWeather],
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    ["location"] = "Seattle",
                    ["units"] = "F"
                }
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.System, "You're a helpful weather assistant."),
                new(ChatRole.User, "What's the weather like?")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);
            Console.WriteLine($"\nYanıt: {response.Text}");

            #endregion
        }
    }
}