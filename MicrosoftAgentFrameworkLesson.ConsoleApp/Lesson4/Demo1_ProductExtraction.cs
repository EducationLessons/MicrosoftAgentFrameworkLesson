using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using MicrosoftAgentFrameworkLesson.ConsoleApp.Models;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

/// <summary>
/// DEMO 1 — Extracting Product Information
///
/// This demo shows how to extract structured product information
/// from unstructured text descriptions.
/// </summary>
public static class Demo1_ProductExtraction
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Product Information Extraction      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // Create agent configured for ProductInfo structured output
        var agent = StructuredOutputSetup.CreateStructuredAgent<ProductInfo>(
            chatClient,
            agentName: "ProductExtractor",
            instructions: "You extract product information from text descriptions. " +
                         "Identify the product name, brand, price, category, and key features.",
            schemaDescription: "Product information including name, brand, price, category, and features"
        );

        // Example 1: Laptop description
        Console.WriteLine("── Example 1: Extract laptop information ──\n");
        const string laptopText = """
            The Dell XPS 15 is a premium laptop featuring an Intel Core i7 processor,
            16GB RAM, and a stunning 4K OLED display. Priced at $1,899, it's perfect
            for creative professionals. Key features include Thunderbolt 4 ports,
            backlit keyboard, and 512GB SSD storage.
            """;

        Console.WriteLine("Input text:");
        Console.WriteLine(laptopText);
        Console.WriteLine("\nExtracting product information...\n");

        var response1 = await agent.RunAsync<ProductInfo>(laptopText, serializerOptions: JsonSerializerOptions.Web);
        var product1 = response1.Result;

        Console.WriteLine("Extracted Product:");
        StructuredOutputSetup.PrintJson(product1);

        // Example 2: Smartphone description
        Console.WriteLine("\n\n── Example 2: Extract smartphone information ──\n");
        const string phoneText = """
            Samsung Galaxy S24 Ultra - The flagship smartphone from Samsung is now
            available for $1,299. This device boasts a 200MP camera, 6.8-inch Dynamic
            AMOLED display, S Pen support, and 5G connectivity. It's the ultimate
            phone for photography enthusiasts and power users.
            """;

        Console.WriteLine("Input text:");
        Console.WriteLine(phoneText);
        Console.WriteLine("\nExtracting product information...\n");

        var response2 = await agent.RunAsync<ProductInfo>(phoneText, serializerOptions: JsonSerializerOptions.Web);
        var product2 = response2.Result;

        Console.WriteLine("Extracted Product:");
        StructuredOutputSetup.PrintJson(product2);

        Console.WriteLine("\n✓ Demo 1 completed successfully!");
    }
}
