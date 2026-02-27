using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Demonstrates IChatClient.GetStreamingResponseAsync:
/// token-by-token streaming and streaming multi-turn conversation.
/// Scenario: Programming concept explainer.
/// </summary>
public static class StreamingChatDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IChatClient client = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== IChatClient — GetStreamingResponseAsync (Streaming) ======\n");

        // Demo 1: Simple streaming — tokens printed as they arrive
        Console.WriteLine("--- Demo 1: Simple Streaming ---");
        Console.Write("A: ");
        await foreach (ChatResponseUpdate update in
            client.GetStreamingResponseAsync("Explain what a hash table is in 3 sentences."))
        {
            Console.Write(update.Text);
        }
        Console.WriteLine("\n");

        // Demo 2: Streaming multi-turn — history updated from streamed updates
        Console.WriteLine("--- Demo 2: Streaming Multi-Turn ---");
        var history = new List<ChatMessage>();
        string[] questions =
        [
            "What is a linked list?",
            "How does it differ from an array?"
        ];

        foreach (var question in questions)
        {
            Console.WriteLine($"Q: {question}");
            history.Add(new ChatMessage(ChatRole.User, question));

            Console.Write("A: ");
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
