using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 5 — Multimodal (Using Images with Agents)                 ║
// ║                                                                   ║
// ║  This lesson demonstrates how to use images with agents.          ║
// ║                                                                   ║
// ║  Key concepts:                                                    ║
// ║    • ChatMessage with TextContent + UriContent                    ║
// ║    • Single and multiple image analysis                           ║
// ║    • Combining images with structured output                      ║
// ║    • Multi-turn conversational image analysis                     ║
// ║    • Streaming image analysis                                     ║
// ╚═══════════════════════════════════════════════════════════════════╝

var chatClient = MultimodalSetup.CreateChatClient();

while (true)
{
    Console.WriteLine("\n══════════════════════════════════════════════════");
    Console.WriteLine("  Lesson 5 — Multimodal (Images) Demos");
    Console.WriteLine("══════════════════════════════════════════════════");
    Console.WriteLine("  1. Basic Image Analysis");
    Console.WriteLine("  2. Image Comparison");
    Console.WriteLine("  3. Image + Structured Output");
    Console.WriteLine("  4. Conversational Image Analysis");
    Console.WriteLine("  5. Streaming Image Analysis");
    Console.WriteLine("  A. Run ALL demos");
    Console.WriteLine("  Q. Quit");
    Console.WriteLine("══════════════════════════════════════════════════");
    Console.Write("  Choice: ");

    var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
                await Demo1_BasicImageAnalysis.RunAsync(chatClient);
                break;
            case "2":
                await Demo2_ImageComparison.RunAsync(chatClient);
                break;
            case "3":
                await Demo3_ImageWithStructuredOutput.RunAsync(chatClient);
                break;
            case "4":
                await Demo4_ConversationalImageAnalysis.RunAsync(chatClient);
                break;
            case "5":
                await Demo5_StreamingImageAnalysis.RunAsync(chatClient);
                break;
            case "A":
                await Demo1_BasicImageAnalysis.RunAsync(chatClient);
                await Demo2_ImageComparison.RunAsync(chatClient);
                await Demo3_ImageWithStructuredOutput.RunAsync(chatClient);
                await Demo4_ConversationalImageAnalysis.RunAsync(chatClient);
                await Demo5_StreamingImageAnalysis.RunAsync(chatClient);
                break;
            case "Q":
                return;
            default:
                Console.WriteLine("  Invalid choice. Please try again.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n  Error: {ex.Message}");
    }
}
