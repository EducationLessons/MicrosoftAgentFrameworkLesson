using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 1: In-Memory Chat History Storage
///
/// When a provider does not require server-side persistence, Agent Framework
/// keeps the full conversation history locally inside AgentSession.state via
/// InMemoryChatHistoryProvider (the default when no provider is specified).
///
/// After the conversation, the stored ChatMessage list can be retrieved directly
/// from the provider so you can inspect or log every message exchanged.
/// </summary>
public static class Demo1_InMemoryStorage
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 1: In-Memory Chat History Storage ===");
        Console.WriteLine();

        // Build the agent.
        // InMemoryChatHistoryProvider is the default — history is stored in AgentSession.state.
        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(instructions: "You are a helpful assistant.", name: "Assistant");

        // Create a session — each session has its own isolated history.
        AgentSession session = await agent.CreateSessionAsync();

        // Turn 1 — introduce context the agent should remember.
        Console.WriteLine("Turn 1 — User: My name is Alice. Remember it.");
        AgentResponse r1 = await agent.RunAsync("My name is Alice. Remember it.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // Turn 2 — verify the agent recalls the context from turn 1.
        Console.WriteLine("Turn 2 — User: What is my name?");
        AgentResponse r2 = await agent.RunAsync("What is my name?", session);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();

        // Turn 3 — continue with another topic; history still accumulated.
        Console.WriteLine("Turn 3 — User: Tell me a short pirate joke.");
        AgentResponse r3 = await agent.RunAsync("Tell me a short pirate joke.", session);
        Console.WriteLine($"Agent: {r3.Text}");
        Console.WriteLine();

        // Access the raw message list stored inside the session via the provider.
        // GetService<T> walks the agent pipeline to find the registered provider instance.
        var provider = agent.GetService<InMemoryChatHistoryProvider>();

        // InMemoryChatHistoryProvider implements IList<ChatMessage> — iterate directly.
        Console.WriteLine($"Total messages stored in session: {provider?.Count ?? 0}");
        if (provider is not null)
        {
            foreach (var msg in provider)
            {
                string preview = msg.Text is { Length: > 0 }
                    ? msg.Text[..Math.Min(70, msg.Text.Length)]
                    : "(no text content)";
                Console.WriteLine($"  [{msg.Role,10}] {preview}");
            }
        }

        Console.WriteLine();
    }
}
