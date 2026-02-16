using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// DEMO 5 — Building Custom Input Messages
///
/// Shows how to construct ChatMessage objects with various
/// content types to send as input to the agent.
/// </summary>
public static class Demo5_CustomInputMessages
{
    public static async Task RunAsync(ChatClientAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 5 — Custom Input Messages                  ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // 5a. Simple text input
        Console.WriteLine("── 5a. Simple TextContent input ──");
        var simpleInput = new ChatMessage(ChatRole.User, "List 3 must-see places in Amsterdam.");

        var simpleResponse = await agent.RunAsync(simpleInput);
        Console.WriteLine(simpleResponse.Text);

        // 5b. Multi-content input (text + URI)
        Console.WriteLine("\n── 5b. Multi-content input (TextContent + UriContent) ──");
        var multiContentInput = new ChatMessage(ChatRole.User,
        [
            new TextContent("Based on this photo, what season is it in Amsterdam?"),
            new UriContent("https://example.com/amsterdam-canal.jpg", "image/jpeg")
        ]);

        Console.WriteLine($"  Input message has {multiContentInput.Contents.Count} content items:");
        foreach (var c in multiContentInput.Contents)
            Console.WriteLine($"    ├─ {c.GetType().Name}");

        // Note: This would work with vision-capable models.
        // For this demo, we send just the text part to avoid errors.
        var textOnly = new ChatMessage(ChatRole.User, "What season is best to visit Amsterdam canals?");
        var seasonResponse = await agent.RunAsync(textOnly);
        Console.WriteLine($"\n  Agent response: {AgentSetup.Truncate(seasonResponse.Text, 150)}");

        // 5c. Conversation history — multiple messages as context
        Console.WriteLine("\n── 5c. Conversation with message history ──");

        var history = new List<ChatMessage>
        {
            new(ChatRole.User, "What is the weather like in Amsterdam in December?"),
        };

        var firstResponse = await agent.RunAsync(history);
        Console.WriteLine($"  User: What is the weather like in Amsterdam in December?");
        Console.WriteLine($"  Agent: {AgentSetup.Truncate(firstResponse.Text, 120)}");

        // Add the assistant's response and a follow-up to the history
        history.AddRange(firstResponse.Messages);
        history.Add(new ChatMessage(ChatRole.User, "Should I pack an umbrella?"));

        var followUpResponse = await agent.RunAsync(history);
        Console.WriteLine($"\n  User: Should I pack an umbrella?");
        Console.WriteLine($"  Agent: {AgentSetup.Truncate(followUpResponse.Text, 120)}");

        Console.WriteLine("\n  Total messages in conversation: " + (history.Count + followUpResponse.Messages.Count));
    }
}
