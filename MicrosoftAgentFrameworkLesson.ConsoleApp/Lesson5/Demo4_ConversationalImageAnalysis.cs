using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// DEMO 4 — Conversational Image Analysis
///
/// Demonstrates a multi-turn conversation about an image,
/// where the agent retains context from previous messages.
/// </summary>
public static class Demo4_ConversationalImageAnalysis
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 4 — Conversational Image Analysis       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = MultimodalSetup.CreateVisionAgent(
            chatClient,
            agentName: "ConversationalVision",
            instructions: "You are helpful agent that analyzes images and answers follow-up questions about them."
        );

        const string imageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg/1280px-Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg";

        Console.WriteLine($"Image URL: {imageUrl}\n");

        // Turn 1: Initial image description
        Console.WriteLine("── Turn 1: What is in this image? ──\n");

        ChatMessage imageMessage = new(ChatRole.User, [
            new TextContent("What is in this image?"),
            new UriContent(imageUrl, "image/jpeg")
        ]);

        var response1 = await agent.RunAsync(imageMessage);
        Console.WriteLine($"Agent: {response1}\n");

        // Turn 2: Follow-up question (text only, agent remembers the image)
        Console.WriteLine("── Turn 2: Follow-up about architecture ──\n");

        var messages = new List<ChatMessage>
        {
            imageMessage,
            new ChatMessage(ChatRole.Assistant, response1.ToString()),
            new ChatMessage(ChatRole.User, "What architectural style is the building in? When was it built?")
        };

        var response2 = await agent.RunAsync(messages);
        Console.WriteLine($"Agent: {response2}\n");

        // Turn 3: Another follow-up
        Console.WriteLine("── Turn 3: Follow-up about visiting ──\n");

        messages.Add(new ChatMessage(ChatRole.Assistant, response2.ToString()));
        messages.Add(new ChatMessage(ChatRole.User, "If I wanted to visit this place, what would you recommend? Best time of year?"));

        var response3 = await agent.RunAsync(messages);
        Console.WriteLine($"Agent: {response3}");

        Console.WriteLine("\n\n✓ Demo 4 completed successfully!");
    }
}
