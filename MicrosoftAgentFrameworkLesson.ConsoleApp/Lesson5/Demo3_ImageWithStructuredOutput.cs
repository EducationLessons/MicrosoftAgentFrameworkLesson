using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// Model for structured image analysis output
/// </summary>
public class ImageAnalysisResult
{
    [JsonPropertyName("subject")]
    public string? Subject { get; set; }

    [JsonPropertyName("setting")]
    public string? Setting { get; set; }

    [JsonPropertyName("colors")]
    public List<string>? Colors { get; set; }

    [JsonPropertyName("mood")]
    public string? Mood { get; set; }

    [JsonPropertyName("objects")]
    public List<string>? Objects { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

/// <summary>
/// DEMO 3 — Image Analysis with Structured Output
///
/// Combines multimodal input (images) with structured output (JSON schema)
/// to get image analysis results in a strongly-typed C# object.
/// </summary>
public static class Demo3_ImageWithStructuredOutput
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 3 — Image + Structured Output           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // Create JSON schema from ImageAnalysisResult
        JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(ImageAnalysisResult));

        var chatOptions = new ChatOptions
        {
            ResponseFormat = ChatResponseFormat.ForJsonSchema(
                schema: schema,
                schemaName: "ImageAnalysisResult",
                schemaDescription: "Structured analysis of an image including subject, setting, colors, mood, objects, and description")
        };

        var agent = chatClient.AsAIAgent(new ChatClientAgentOptions
        {
            Name = "StructuredVisionAgent",
            Description = "Analyze images and return structured JSON data about the image content.",
            ChatOptions = chatOptions
        });

        // Example 1: Nature image
        Console.WriteLine("── Example 1: Analyze nature image ──\n");

        const string imageUrl1 = "https://upload.wikimedia.org/wikipedia/commons/thumb/d/dd/Gfp-wisconsin-madison-the-nature-boardwalk.jpg/2560px-Gfp-wisconsin-madison-the-nature-boardwalk.jpg";
        Console.WriteLine($"Image URL: {imageUrl1}\n");

        ChatMessage message1 = new(ChatRole.User, [
            new TextContent("Analyze this image and extract structured information about it."),
            new UriContent(imageUrl1, "image/jpeg")
        ]);

        var response1 = await agent.RunAsync(message1);
        var analysis1 = response1.Deserialize<ImageAnalysisResult>(JsonSerializerOptions.Web);

        Console.WriteLine("Structured Analysis:");
        Console.WriteLine($"  Subject:     {analysis1?.Subject}");
        Console.WriteLine($"  Setting:     {analysis1?.Setting}");
        Console.WriteLine($"  Mood:        {analysis1?.Mood}");
        Console.WriteLine($"  Colors:      {string.Join(", ", analysis1?.Colors ?? [])}");
        Console.WriteLine($"  Objects:     {string.Join(", ", analysis1?.Objects ?? [])}");
        Console.WriteLine($"  Description: {analysis1?.Description}");

        // Example 2: Castle image
        Console.WriteLine("\n\n── Example 2: Analyze architecture image ──\n");

        const string imageUrl2 = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a1/Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg/1280px-Neuschwanstein_Castle_from_the_Marienbrucke%2C_2011_June.jpg";
        Console.WriteLine($"Image URL: {imageUrl2}\n");

        ChatMessage message2 = new(ChatRole.User, [
            new TextContent("Analyze this image and extract structured information about it."),
            new UriContent(imageUrl2, "image/jpeg")
        ]);

        var response2 = await agent.RunAsync(message2);
        var analysis2 = response2.Deserialize<ImageAnalysisResult>(JsonSerializerOptions.Web);

        Console.WriteLine("Structured Analysis:");
        Console.WriteLine($"  Subject:     {analysis2?.Subject}");
        Console.WriteLine($"  Setting:     {analysis2?.Setting}");
        Console.WriteLine($"  Mood:        {analysis2?.Mood}");
        Console.WriteLine($"  Colors:      {string.Join(", ", analysis2?.Colors ?? [])}");
        Console.WriteLine($"  Objects:     {string.Join(", ", analysis2?.Objects ?? [])}");
        Console.WriteLine($"  Description: {analysis2?.Description}");

        Console.WriteLine("\n\nRaw JSON output:");
        var json = JsonSerializer.Serialize(analysis2, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);

        Console.WriteLine("\n\n✓ Demo 3 completed successfully!");
    }
}
