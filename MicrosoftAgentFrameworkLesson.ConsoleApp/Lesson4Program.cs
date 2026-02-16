using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson4;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 4 — Structured Output with Agents                        ║
// ║                                                                   ║
// ║  This lesson demonstrates how to produce structured output        ║
// ║  from agents using JSON schema-based response formatting.         ║
// ║                                                                   ║
// ║  Key concepts:                                                    ║
// ║    • ChatResponseFormat configuration                             ║
// ║    • AIJsonUtilities.CreateJsonSchema                             ║
// ║    • response.Deserialize<T>()                                    ║
// ║    • Streaming with structured output                             ║
// ║    • Complex nested structures                                    ║
// ╚═══════════════════════════════════════════════════════════════════╝

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class Lesson4Program
{
    public static async Task RunAsync()
    {
        var chatClient = StructuredOutputSetup.CreateChatClient();

        while (true)
        {
            Console.WriteLine("\n══════════════════════════════════════════════════");
            Console.WriteLine("  Lesson 4 — Structured Output Demos");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine("  1. Product Information Extraction");
            Console.WriteLine("  2. Event Planning");
            Console.WriteLine("  3. Recipe Parsing");
            Console.WriteLine("  4. Streaming Structured Output");
            Console.WriteLine("  5. Complex Nested Structures");
            Console.WriteLine("  A. Run ALL demos");
            Console.WriteLine("  B. Back to Main Menu");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.Write("  Choice: ");

            var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await Demo1_ProductExtraction.RunAsync(chatClient);
                        break;
                    case "2":
                        await Demo2_EventPlanning.RunAsync(chatClient);
                        break;
                    case "3":
                        await Demo3_RecipeParsing.RunAsync(chatClient);
                        break;
                    case "4":
                        await Demo4_StreamingStructuredOutput.RunAsync(chatClient);
                        break;
                    case "5":
                        await Demo5_ComplexNestedStructures.RunAsync(chatClient);
                        break;
                    case "A":
                        await Demo1_ProductExtraction.RunAsync(chatClient);
                        await Demo2_EventPlanning.RunAsync(chatClient);
                        await Demo3_RecipeParsing.RunAsync(chatClient);
                        await Demo4_StreamingStructuredOutput.RunAsync(chatClient);
                        await Demo5_ComplexNestedStructures.RunAsync(chatClient);
                        break;
                    case "B":
                        return;
                    default:
                        Console.WriteLine("  Invalid choice. Please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"   Inner: {ex.InnerException.Message}");
            }
        }
    }
}
