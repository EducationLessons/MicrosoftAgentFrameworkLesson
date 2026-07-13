using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step14: HostedCodeInterpreterTool
    // Modelin urettigi kodu, provider'in kendi sandbox ortaminda calistirmasina
    // izin veren isaretci tool. Kodu biz calistirmayiz; OpenAI kendi guvenli
    // sandbox'inda calistirip sonucu doner.
    public static class Step14_HostedCodeInterpreterToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Step14: HostedCodeInterpreterTool ======\n");

            var chatOptions = new ChatOptions
            {
                Tools = [new HostedCodeInterpreterTool()]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "1'den 20'ye kadar olan Fibonacci sayilarini hesaplayan bir Python kodu yaz ve calistirip sonucu goster.")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
        }
    }
}
