using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;
using System.ComponentModel;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.
#pragma warning disable MEAI001 // HostedToolSearchTool henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step17: HostedToolSearchTool
    // Cok sayida arac tanimlandiginda, hepsini bir defada modelin baglamina
    // (context) yerlestirmek yerine, modelin ihtiyaci oldukca aramasini
    // (tool search) saglayan isaretci tool. Bu sayede kullanilmayan arac
    // tanimlari gereksiz token tuketmez. Aramayi provider kendisi yapar.
    public static class Step17_HostedToolSearchToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Step17: HostedToolSearchTool ======\n");

            // Ornek amacli birkac client-side AIFunction tanimlaniyor. HostedToolSearchTool
            // listede oldugunda, bu araclarin tanimlari on baglama yuklenmez; model gerektiginde
            // arac aramasi yaparak ilgili araci kesfeder.
            AIFunction getWeather = AIFunctionFactory.Create(
                ([Description("Sehir adi")] string city) => $"{city} icin hava 22 derece ve gunesli.",
                "get_weather",
                "Belirtilen sehir icin hava durumunu getirir.");

            AIFunction getExchangeRate = AIFunctionFactory.Create(
                ([Description("Para birimi kodu, ornek: USD")] string currency) => $"1 {currency} = 34.5 TRY",
                "get_exchange_rate",
                "Belirtilen para biriminin TRY karsisindaki kurunu getirir.");

            var chatOptions = new ChatOptions
            {
                Tools = [new HostedToolSearchTool(), getWeather, getExchangeRate]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "Istanbul'daki hava durumu nasil?")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
        }
    }
}
