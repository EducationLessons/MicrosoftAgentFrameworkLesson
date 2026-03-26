using System.Text;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class TextCompletionsAndChatDemo
{
    public static async Task RunAsync()
    {
        // 1. Retrieve API key securely from environment
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set the OPEN_AI_KEY environment variable.");
            return;
        }

        // 2. Create an IChatClient via Microsoft.Extensions.AI
        IChatClient chatClient = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient();

        // ──────────────────────────────────────────────
        // PART 1 — Text Completion (one-shot interaction)
        // ──────────────────────────────────────────────
        Console.WriteLine("═══ Part 1: Text Completion ═══\n");

        var singleResponse = await chatClient.GetResponseAsync(
            "List three benefits of reading books regularly in one sentence each.");
        Console.WriteLine(singleResponse.Text);

        // Practical example: classify book genres from descriptions
        Console.WriteLine("\n═══ Part 1b: Book Genre Classification ═══\n");

        StringBuilder classifyPrompt = new();
        classifyPrompt.AppendLine("Classify each book description into a genre. Output: Number, Genre, One-word reason.");
        classifyPrompt.AppendLine();
        classifyPrompt.AppendLine("Book 1: A detective in 1920s Chicago hunts a serial killer while battling his own demons.");
        classifyPrompt.AppendLine("Book 2: Two astronauts stranded on Mars must engineer an escape using only salvaged parts.");
        classifyPrompt.AppendLine("Book 3: A young baker discovers her grandmother's recipes hold the key to an ancient family curse.");

        var classifyResponse = await chatClient.GetResponseAsync(classifyPrompt.ToString());
        Console.WriteLine(classifyResponse.Text);

        // ──────────────────────────────────────────────
        // PART 2 — Conversation (AI has no built-in memory)
        // ──────────────────────────────────────────────
        Console.WriteLine("\n═══ Part 2: Conversation Memory ═══\n");

        // Without history — the model forgets
        await chatClient.GetResponseAsync("My favorite genre is science fiction.");
        var forgetResponse = await chatClient.GetResponseAsync("What is my favorite genre?");
        Console.WriteLine($"Without history → {forgetResponse.Text}");

        // With history — the model remembers
        List<ChatMessage> history = new();
        history.Add(new ChatMessage(ChatRole.User, "My favorite genre is science fiction."));

        var remember1 = await chatClient.GetResponseAsync(history);
        history.AddMessages(remember1);

        history.Add(new ChatMessage(ChatRole.User, "What is my favorite genre?"));
        var remember2 = await chatClient.GetResponseAsync(history);
        history.AddMessages(remember2);
        Console.WriteLine($"With history    → {remember2.Text}");

        // ──────────────────────────────────────────────
        // PART 3 — The Three Chat Roles (System, User, Assistant)
        // ──────────────────────────────────────────────
        Console.WriteLine("\n═══ Part 3: System Role — Librarian Persona ═══\n");

        List<ChatMessage> librarianChat = new()
        {
            new ChatMessage(ChatRole.System,
                "You are a knowledgeable librarian named Mira. " +
                "Recommend books based on the reader's mood and preferences. " +
                "Keep answers short — at most three sentences. " +
                "If asked about non-book topics, politely steer the conversation back to books.")
        };

        librarianChat.Add(new ChatMessage(ChatRole.User,
            "I feel adventurous today. What should I read?"));

        var librarianResponse = await chatClient.GetResponseAsync(librarianChat);
        librarianChat.AddMessages(librarianResponse);
        Console.WriteLine($"Mira: {librarianResponse.Text}");

        // Follow-up — Mira remembers the mood
        librarianChat.Add(new ChatMessage(ChatRole.User,
            "Do you have something similar but set in space?"));

        var followUp = await chatClient.GetResponseAsync(librarianChat);
        Console.WriteLine($"Mira: {followUp.Text}");

        // ──────────────────────────────────────────────
        // PART 4 — Interactive Chat Loop
        // ──────────────────────────────────────────────
        Console.WriteLine("\n═══ Part 4: Interactive Book Advisor Chat ═══");
        Console.WriteLine("(type 'quit' to exit)\n");

        List<ChatMessage> conversation = new()
        {
            new ChatMessage(ChatRole.System,
                "You are a friendly book advisor. Help users discover their next great read. " +
                "Ask about their mood, preferred genres, and past favorites to give personalized suggestions. " +
                "Be concise and enthusiastic.")
        };

        while (true)
        {
            Console.Write("You: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) ||
                input.Equals("quit", StringComparison.OrdinalIgnoreCase))
                break;

            conversation.Add(new ChatMessage(ChatRole.User, input));

            var chatResponse = await chatClient.GetResponseAsync(conversation);
            conversation.AddMessages(chatResponse);

            Console.WriteLine($"Advisor: {chatResponse.Text}\n");
        }

        Console.WriteLine("\nHappy reading!");
    }
}
