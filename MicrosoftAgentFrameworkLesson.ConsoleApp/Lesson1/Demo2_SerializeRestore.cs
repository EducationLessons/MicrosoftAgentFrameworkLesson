using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 2: Serialization and Restoration
///
/// An AgentSession can be serialised to a JsonElement so it survives
/// application restarts. Store the JSON in a file, database, or blob storage
/// and deserialise it later to resume the conversation exactly where it left off.
///
/// Important: always restore a session with the same agent/provider
/// configuration that created it.
/// </summary>
public static class Demo2_SerializeRestore
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 2: Serialization and Restoration ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(instructions: "You are a helpful assistant.", name: "Assistant");

        // Phase 1: start a conversation and serialise the session
        Console.WriteLine("--- Phase 1: starting conversation ---");
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("User : Remember that the project name is 'Phoenix'.");
        AgentResponse r1 = await agent.RunAsync("Remember that the project name is 'Phoenix'.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // Serialise - the result is a plain JsonElement you can write anywhere.
        JsonElement serialised = await agent.SerializeSessionAsync(session);
        string json = serialised.GetRawText();

        Console.WriteLine($"Session serialised ({json.Length} characters).");
        Console.WriteLine();

        // Simulate persisting to durable storage (file, DB, blob, etc.).
        // In a real application: File.WriteAllText("session.json", json);
        JsonElement reloaded = JsonDocument.Parse(json).RootElement;

        // Phase 2: restore the session after a restart
        Console.WriteLine("--- Phase 2: resuming from serialised snapshot ---");
        AgentSession resumed = await agent.DeserializeSessionAsync(reloaded);

        Console.WriteLine("User : What is the project name?");
        AgentResponse r2 = await agent.RunAsync("What is the project name?", resumed);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();
    }
}
