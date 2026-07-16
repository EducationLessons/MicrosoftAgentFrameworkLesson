using System.Text;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// DEMO 4 — Streaming with Structured Output
///
/// This demo shows how to use streaming with structured output.
/// While streaming, you get progressive text updates, and after
/// the stream completes, you can deserialize the final result.
/// </summary>
public static class Demo4_StreamingStructuredOutput
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 4 — Streaming Structured Output         ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var agent = StructuredOutputSetup.CreateStructuredAgent<ProductInfo>(
            chatClient,
            agentName: "ProductStreamer",
            instructions: "Extract product information from descriptions.",
            schemaDescription: "Product information with name, brand, price, category, and features"
        );

        Console.WriteLine("── Streaming product extraction ──\n");
        const string productText = """
            The Apple MacBook Pro 16-inch M3 Max is the ultimate laptop for
            professionals, priced at $3,499. Features include: 16-inch Liquid
            Retina XDR display, M3 Max chip with 16-core CPU and 40-core GPU,
            64GB unified memory, 2TB SSD storage, and up to 22 hours of battery life.
            Perfect for video editing, 3D rendering, and software development.
            """;

        Console.WriteLine("Input text:");
        Console.WriteLine(productText);
        Console.WriteLine("\n── Streaming updates (raw JSON chunks) ──\n");

        var textBuilder = new StringBuilder();
        await foreach (var update in agent.RunStreamingAsync(productText))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                textBuilder.Append(update.Text);
                Console.Write(update.Text);
            }
        }

        Console.WriteLine("\n\n── Deserializing final structured output ──\n");

        // Note: With streaming, we need to manually parse the accumulated JSON
        // or use ToAgentResponseAsync() extension method
        var finalResponse = await agent.RunStreamingAsync(productText).ToAgentResponseAsync();
        var product = JsonSerializer.Deserialize<ProductInfo>(finalResponse.Text, JsonSerializerOptions.Web);

        Console.WriteLine("Final Structured Product:");
        StructuredOutputSetup.PrintJson(product);

        Console.WriteLine("\n✓ Demo 4 completed successfully!");
    }
}
