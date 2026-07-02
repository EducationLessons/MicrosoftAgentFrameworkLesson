using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp
{
    public static class StreamingChatDemo
    {
        public static async Task RunAsync()
        {
            var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
                         ?? throw new InvalidOperationException("OPEN_AI_KEY ortam değişkenini ayarlayın.");

            IChatClient client = new OpenAIClient(apiKey)
                .GetChatClient("gpt-4o-mini")
                .AsIChatClient();

            Console.WriteLine("====== IChatClient — GetStreamingResponseAsync (Akış) ======\n");

            // Demo 1: Basit akış — belirteçler geldikçe yazdırılır
            Console.WriteLine("--- Demo 1: Basit Akış ---");
            Console.Write("C: ");
            await foreach (ChatResponseUpdate update in
                           client.GetStreamingResponseAsync("Bir hash tablosunun ne olduğunu 3 cümlede açıklayın."))
            {
                Console.Write(update.Text);
            }

            Console.WriteLine("\n");

            // Demo 2: Akış halinde çok turlu sohbet — geçmiş, akan güncellemelerden güncellenir
            Console.WriteLine("--- Demo 2: Akış Halinde Çok Turlu Sohbet ---");
            var history = new List<ChatMessage>();
            string[] questions =
            [
                "Bağlı liste (linked list) nedir?",
                "Bir diziden (array) farkı nedir?"
            ];

            foreach (var question in questions)
            {
                Console.WriteLine($"S: {question}");
                history.Add(new ChatMessage(ChatRole.User, question));

                Console.Write("C: ");
                var updates = new List<ChatResponseUpdate>();
                await foreach (ChatResponseUpdate update in
                               client.GetStreamingResponseAsync(history))
                {
                    Console.Write(update.Text);
                    updates.Add(update);
                }

                Console.WriteLine("\n");
                history.AddMessages(updates);
            }
        }
    }
}
