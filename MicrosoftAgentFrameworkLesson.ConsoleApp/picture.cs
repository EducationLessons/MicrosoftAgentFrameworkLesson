using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// Sends a local image to the agent as DataContent and prints the interpretation.
/// </summary>
public static class Picture
{
    public static async Task RunAsync(ChatClientAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 6 — Picture as DataContent               ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var imagePath = Path.Combine(AppContext.BaseDirectory, "picture.jpg");
        var imageBytes = await File.ReadAllBytesAsync(imagePath);

        var message = new ChatMessage(ChatRole.User,
        [
            new TextContent("Bu resimde ne görüyorsun? Resmi kısa ve anlaşılır şekilde yorumla."),
            new DataContent(imageBytes, "image/jpeg")
        ]);

        Console.WriteLine($"  picture.jpg ({imageBytes.Length:N0} bytes) DataContent olarak gönderiliyor...\n");

        AgentResponse response = await agent.RunAsync(message);

        Console.WriteLine("  Agent response:");
        Console.WriteLine(response.Text);
    }
}
