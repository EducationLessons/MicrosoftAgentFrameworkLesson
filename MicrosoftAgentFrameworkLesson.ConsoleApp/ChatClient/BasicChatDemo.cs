using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.ChatClient;

/// <summary>
/// Demonstrates IChatClient.GetResponseAsync:
/// single question, system prompt, and multi-turn conversation history.
/// Scenario: IT help desk assistant.
/// </summary>
public static class BasicChatDemo
{
    public static async Task RunAsync()
    {
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("Set OPEN_AI_KEY environment variable.");

        IChatClient client = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        Console.WriteLine("====== IChatClient — GetResponseAsync (Basic Chat) ======\n");

        // Demo 1: Single question
        Console.WriteLine("--- Demo 1: Single Question ---");
        ChatResponse r1 = await client.GetResponseAsync("What does RAM stand for in computers?");
        Console.WriteLine(r1.Text);
        Console.WriteLine();

        // Demo 2: System prompt + user message
        Console.WriteLine("--- Demo 2: System Prompt ---");
        ChatResponse r2 = await client.GetResponseAsync(
        [
            new ChatMessage(ChatRole.System, "You are a concise IT support agent. Answer in one sentence."),
            new ChatMessage(ChatRole.User, "Why is my computer running slowly?")
        ]);
        Console.WriteLine(r2.Text);
        Console.WriteLine();

        // Demo 3: Multi-turn conversation with history
        Console.WriteLine("--- Demo 3: Multi-Turn Conversation ---");
        var history = new List<ChatMessage>();
        string[] questions =
        [
            "What operating system does most of the internet run on?",
            "What is its market share among servers?",
            "Name one popular web server software for it."
        ];

        foreach (var question in questions)
        {
            Console.WriteLine($"Q: {question}");
            history.Add(new ChatMessage(ChatRole.User, question));

            ChatResponse response = await client.GetResponseAsync(history);
            Console.WriteLine($"A: {response.Text}");
            history.AddMessages(response);
            Console.WriteLine();
        }
    }
}
