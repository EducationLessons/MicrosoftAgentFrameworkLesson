using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// DEMO 2 — Image Comparison
///
/// Demonstrates sending multiple images in a single ChatMessage
/// and asking the agent to compare them.
/// </summary>
public static class Demo2_ImageComparison
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — Image Comparison                    ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = MultimodalSetup.CreateVisionAgent(
            chatClient,
            agentName: "ImageComparer",
            instructions: "You are an agent that compares images and identifies similarities and differences."
        );

        Console.WriteLine("── Comparing two landscape images ──\n");

        const string imageUrl1 = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/dd/Gfp-wisconsin-madison-the-nature-boardwalk.jpg/2560px-Gfp-wisconsin-madison-the-nature-boardwalk.jpg";
        const string imageUrl2 = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1a/24701-nature-702702207.jpg/1280px-24701-nature-702702207.jpg";

        Console.WriteLine($"Image 1 URL: {imageUrl1}");
        Console.WriteLine($"Image 2 URL: {imageUrl2}\n");

        // Create a message with text and two images
        ChatMessage message = new(ChatRole.User, [
            new TextContent("Compare these two images. What are the similarities and differences? Which season does each image represent?"),
            new UriContent(imageUrl1, "image/jpeg"),
            new UriContent(imageUrl2, "image/jpeg")
        ]);

        Console.WriteLine("Agent response:\n");
        var response = await agent.RunAsync(message);
        Console.WriteLine(response);

        Console.WriteLine("\n\n✓ Demo 2 completed successfully!");
    }
}
