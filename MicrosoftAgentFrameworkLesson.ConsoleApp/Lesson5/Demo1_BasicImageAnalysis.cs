using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// DEMO 1 — Basic Image Analysis
///
/// Demonstrates sending an image URL to an agent using UriContent
/// and receiving a text description of the image.
/// </summary>
public static class Demo1_BasicImageAnalysis
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Basic Image Analysis                ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = MultimodalSetup.CreateVisionAgent(
            chatClient,
            agentName: "ImageAnalyzer",
            instructions: "You are a helpful agent that analyzes images and provides detailed, structured descriptions."
        );

        // Example 1: Nature landscape
        Console.WriteLine("── Example 1: Nature Landscape ──\n");

        const string imageUrl1 = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/dd/Gfp-wisconsin-madison-the-nature-boardwalk.jpg/2560px-Gfp-wisconsin-madison-the-nature-boardwalk.jpg";

        Console.WriteLine($"Image URL: {imageUrl1}\n");

        // Create a ChatMessage with both text and image content
        ChatMessage message1 = new(ChatRole.User, [
            new TextContent("What do you see in this image? Describe it in detail."),
            new UriContent(imageUrl1, "image/jpeg")
        ]);

        Console.WriteLine("Agent response:\n");
        var response1 = await agent.RunAsync(message1);
        Console.WriteLine(response1);

        // Example 2: Architecture
        Console.WriteLine("\n\n── Example 2: Architecture ──\n");

        const string imageUrl2 = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg/1280px-Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg";

        Console.WriteLine($"Image URL: {imageUrl2}\n");

        ChatMessage message2 = new(ChatRole.User, [
            new TextContent("What building is this? Provide historical context and architectural details."),
            new UriContent(imageUrl2, "image/jpeg")
        ]);

        Console.WriteLine("Agent response:\n");
        var response2 = await agent.RunAsync(message2);
        Console.WriteLine(response2);

        Console.WriteLine("\n\n✓ Demo 1 completed successfully!");
    }
}
