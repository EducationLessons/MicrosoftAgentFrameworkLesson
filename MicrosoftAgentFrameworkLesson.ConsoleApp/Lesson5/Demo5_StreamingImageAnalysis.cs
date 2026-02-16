using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// DEMO 5 — Streaming Image Analysis
///
/// Demonstrates streaming the agent's response while it analyzes
/// an image — useful for showing progress on long analyses.
/// </summary>
public static class Demo5_StreamingImageAnalysis
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 5 — Streaming Image Analysis            ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = MultimodalSetup.CreateVisionAgent(
            chatClient,
            agentName: "StreamingVision",
            instructions: "You are a detailed image analyst. Provide thorough descriptions covering composition, colors, subjects, mood, and any notable details."
        );

        const string imageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/dd/Gfp-wisconsin-madison-the-nature-boardwalk.jpg/2560px-Gfp-wisconsin-madison-the-nature-boardwalk.jpg";

        Console.WriteLine($"Image URL: {imageUrl}\n");

        ChatMessage message = new(ChatRole.User, [
            new TextContent("Provide a very detailed analysis of this image. Cover: 1) Main subject, 2) Composition, 3) Color palette, 4) Mood/atmosphere, 5) Notable details."),
            new UriContent(imageUrl, "image/jpeg")
        ]);

        // Stream the response
        Console.WriteLine("── Streaming response ──\n");

        await foreach (var update in agent.RunStreamingAsync(message))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                Console.Write(update.Text);
            }
        }

        Console.WriteLine("\n\n✓ Demo 5 completed successfully!");
    }
}
