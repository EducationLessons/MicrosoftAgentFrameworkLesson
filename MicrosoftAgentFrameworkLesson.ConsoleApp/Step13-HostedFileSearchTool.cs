using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step13: HostedFileSearchTool
    // Onceden yuklenmis dosyalarin bulundugu bir "vector store" uzerinde RAG
    // (Retrieval-Augmented Generation) tarzi arama yapmayi provider'a bildiren
    // isaretci tool. Aramayi biz degil, provider (OpenAI) kendi altyapisinda yapar.
    public static class Step13_HostedFileSearchToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o-mini");

            Console.WriteLine("====== Step13: HostedFileSearchTool ======\n");

            // NOT: "vs_..." degerini, OpenAI Platform'da olusturdugunuz gercek
            // vector store ID'niz ile degistirmeniz gerekir. Buradaki ornek
            // yalnizca tool'un nasil tanimlandigini gostermek icindir.
            var fileSearchTool = new HostedFileSearchTool
            {
                Inputs = [new HostedVectorStoreContent("vs_your_vector_store_id")]
            };

            var chatOptions = new ChatOptions
            {
                Tools = [fileSearchTool]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "Yuklenen dokumanlarda 'garanti sartlari' ile ilgili ne yaziyor?")
            ];

            ChatResponse response = await client.GetResponseAsync(chatHistory, chatOptions);

            Console.WriteLine($"Model yaniti: {response.Text}");
        }
    }
}
