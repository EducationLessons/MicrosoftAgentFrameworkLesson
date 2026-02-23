using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 5: Persisting and Resuming Sessions Across Restarts
///
/// An AgentSession can be serialised to a JsonElement and stored in any
/// durable medium (file, database, blob storage, etc.).  When the application
/// restarts, the session is deserialised and the agent resumes exactly where
/// it left off — without any messages being lost.
///
/// Important: always restore a session with the same agent/provider
/// configuration that created it.
/// </summary>
public static class Demo5_PersistSession
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 5: Persisting Sessions Across Restarts ===");
        Console.WriteLine();

        // Build the agent (uses default InMemoryChatHistoryProvider).
        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(instructions: "You are a helpful assistant.", name: "Assistant");

        // ── Phase 1: establish a conversation ──────────────────────────────
        Console.WriteLine("--- Phase 1: starting conversation ---");
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("User : Remember that the project name is 'Phoenix'.");
        AgentResponse r1 = await agent.RunAsync("Remember that the project name is 'Phoenix'.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // Serialise the full session state to JSON.
        JsonElement serialised = await agent.SerializeSessionAsync(session);
        string json = serialised.GetRawText();

        Console.WriteLine("Session serialised to JSON.");
        Console.WriteLine($"Payload size: {json.Length} characters");
        Console.WriteLine();

        // Simulate storing the payload to durable storage and then reloading it.
        // In a real application this would be a file write / database insert.
        JsonElement reloaded = JsonDocument.Parse(json).RootElement;

        // ── Phase 2: resume from the saved snapshot ────────────────────────
        Console.WriteLine("--- Phase 2: resuming from serialised snapshot ---");
        AgentSession resumed = await agent.DeserializeSessionAsync(reloaded);

        Console.WriteLine("User : What is the project name?");
        AgentResponse r2 = await agent.RunAsync("What is the project name?", resumed);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();

        Console.WriteLine("User : Also, what city is known as the City of Light?");
        AgentResponse r3 = await agent.RunAsync("Also, what city is known as the City of Light?", resumed);
        Console.WriteLine($"Agent: {r3.Text}");
        Console.WriteLine();
    }
}
