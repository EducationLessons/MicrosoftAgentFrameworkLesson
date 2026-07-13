using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Responses;

#pragma warning disable OPENAI001 // Responses API henuz deneysel (evaluation) asamasindadir.

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    // Step15: HostedImageGenerationTool
    // Modelin, provider'in kendi altyapisinda gorsel uretmesine izin veren
    // isaretci tool. Gorseli biz degil, OpenAI kendi image generation
    // servisinde uretir ve sonucu (ornegin base64 veri olarak) doner.
    public static class Step15_HostedImageGenerationToolDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam degiskenini ayarlayin.");

            // NOT: gpt-4o-mini, Responses API'nin built-in image_generation aracini
            // desteklemez. Bu yuzden gorsel uretebilen bir model (ornegin gpt-4o)
            // kullaniliyor.
            IChatClient client = new OpenAIClient(apiKey)
                .GetResponsesClient()
                .AsIChatClient("gpt-4o");

            Console.WriteLine("====== Step15: HostedImageGenerationTool ======\n");

            var chatOptions = new ChatOptions
            {
                Tools = [new HostedImageGenerationTool()]
            };

            List<ChatMessage> chatHistory =
            [
                new(ChatRole.User, "Yagmurlu bir gecede neon isikli bir sokak sahnesi ciz.")
            ];

            ChatResponse response;
            try
            {
                response = await client.GetResponseAsync(chatHistory, chatOptions);
            }
            catch (ClientResultException ex) when (ex.Message.Contains("organization must be verified", StringComparison.OrdinalIgnoreCase))
            {
                // HostedImageGenerationTool arka planda gpt-image-1 modelini kullanir ve
                // bu model OpenAI tarafinda "Organization Verification" gerektirir.
                // https://platform.openai.com/settings/organization/general adresinden
                // "Verify Organization" yapip ~15 dakika bekleyin, ardindan tekrar deneyin.
                Console.WriteLine("Gorsel uretimi icin OpenAI organizasyonunuzun dogrulanmasi gerekiyor.");
                Console.WriteLine("Bkz: https://platform.openai.com/settings/organization/general");
                return;
            }

            Console.WriteLine($"Model yaniti: {response.Text}");

            // Uretilen gorsel(ler), yanitin icerikleri arasinda DataContent olarak gelir.
            foreach (var content in response.Messages.SelectMany(m => m.Contents).OfType<DataContent>())
            {
                Console.WriteLine($"Uretilen gorsel media type: {content.MediaType}, boyut: {content.Data.Length} bayt");
            }
        }
    }
}
