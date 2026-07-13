using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Built-in (Hosted) Tools: Bazi provider'lar (ornegin OpenAI Responses API), araci
    // istemci tarafinda calistirmak yerine kendi altyapisinda (hosted) calistirir.
    // Microsoft.Extensions.AI bu yetenekleri modele bildirmek icin isaretci (marker) tipler sunar:
    //   - HostedWebSearchTool      : Web'de arama yapar
    //   - HostedFileSearchTool     : Vector store uzerinden dosya/RAG aramasi yapar
    //   - HostedCodeInterpreterTool: Sandbox ortaminda kod calistirir
    //   - HostedImageGenerationTool: Gorsel uretir
    //   - HostedMcpServerTool      : Uzak bir MCP sunucusunu provider'in kendisi cagirir
    //   - HostedToolSearchTool     : Cok sayida arac arasindan dinamik arac kesfi yapar
    // Bu tipler islevi kendileri yapmaz; ChatOptions.Tools listesine eklenerek provider'a
    // "bu yetenegi kullanabilirsin" sinyalini verir. Isi asil yapan provider'in kendisidir
    // (bu ornekte OpenAI Responses API).
    // Not: Hosted tool'lar Chat Completions API'de degil, Responses API'de desteklenir.
    // Kaynak: https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai
    public static class BuiltInToolsDemo
    {
        public static async Task RunAsync()
        {
            #region Kurulum
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            // Hosted tool'lar (HostedWebSearchTool vb.) yalnizca Responses API uzerinden
            // desteklenir, bu yuzden GetChatClient degil GetResponsesClient kullanilir.
            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Built-in (Hosted) Tool Ornegi: Web Search ======\n");
            #endregion

            #region Hosted Tool Tanimlama
            // HostedWebSearchTool sadece bir isaretcidir; gercek arama islemini OpenAI
            // Responses API kendi tarafinda gerceklestirir. Bizim yapmamiz gereken tek
            // sey bu tool'u ChatOptions.Tools listesine eklemektir.
            var chatOptions = new ChatOptions
            {
                Tools = [new HostedWebSearchTool()]
            };
            #endregion

            #region Sohbet
            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "Bugun .NET 10 ile ilgili guncel bir haber var mi? Kisaca ozetle.")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
            #endregion
        }
    }
}
