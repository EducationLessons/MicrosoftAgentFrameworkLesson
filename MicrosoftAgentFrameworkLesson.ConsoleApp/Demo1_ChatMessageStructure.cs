using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

/// <summary>
/// DEMO 1 — ChatMessage: The Message Container
///
/// Every agent interaction works with ChatMessage objects.
/// A ChatMessage has a Role (user, assistant, system, tool) and a
/// Contents collection of AIContent items.
/// </summary>
public static class Demo1_ChatMessageStructure
{
    public static void Run()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — ChatMessage Structure                ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // 1a. Creating input messages with different content types
        Console.WriteLine("── 1a. Building input ChatMessages ──\n");

        // A simple text message — the most common case
        var textMessage = new ChatMessage(ChatRole.User, "What is the weather like in Amsterdam?");
        Console.WriteLine($"Text message → Role: {textMessage.Role}, Contents: {textMessage.Contents.Count}");
        foreach (var c in textMessage.Contents)
            Console.WriteLine($"  ├─ {c.GetType().Name}: \"{(c as TextContent)?.Text}\"");

        // A message with DataContent (e.g., sending an image for vision models)
        var imageBytes = new byte[] { 0x89, 0x50, 0x4E, 0x47 }; // PNG header bytes (placeholder)
        var dataMessage = new ChatMessage(ChatRole.User,
        [
            new TextContent("What do you see in this image?"),
            new DataContent(imageBytes, "image/png")
        ]);
        Console.WriteLine($"\nMultimodal message → Role: {dataMessage.Role}, Contents: {dataMessage.Contents.Count}");
        foreach (var c in dataMessage.Contents)
            Console.WriteLine($"  ├─ {c.GetType().Name}");

        // A message with UriContent (pointing to a hosted image)
        var uriMessage = new ChatMessage(ChatRole.User,
        [
            new TextContent("Describe this photo:"),
            new UriContent("https://example.com/amsterdam.jpg", "image/jpeg")
        ]);
        Console.WriteLine($"\nURI message → Role: {uriMessage.Role}, Contents: {uriMessage.Contents.Count}");
        foreach (var c in uriMessage.Contents)
        {
            switch (c)
            {
                case TextContent tc:
                    Console.WriteLine($"  ├─ TextContent: \"{tc.Text}\"");
                    break;
                case UriContent uc:
                    Console.WriteLine($"  ├─ UriContent: {uc.Uri}");
                    break;
            }
        }
    }
}
