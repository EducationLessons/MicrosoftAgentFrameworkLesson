using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step12: HostedWebSearchTool
    // Modelin, provider'in (OpenAI) kendi altyapisinda gercek zamanli web aramasi
    // yapmasina izin veren isaretci (marker) tool. Arama islemini biz degil,
    // OpenAI Responses API kendi tarafinda yapar.
    public static class Step12_HostedWebSearchToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Step12: HostedWebSearchTool ======\n");

            var chatOptions = new ChatOptions
            {
                Tools = [new HostedWebSearchTool()]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "Bugun .NET 10 ile ilgili guncel bir haber var mi? Kisaca ozetle.")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
        }
    }
}
