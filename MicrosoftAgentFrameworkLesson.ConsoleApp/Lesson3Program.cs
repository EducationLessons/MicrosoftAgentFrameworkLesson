using MicrosoftAgentFrameworkLesson.ConsoleApp;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 3 — Message Types in the Microsoft Agent Framework        ║
// ║                                                                   ║
// ║  Input and output from agents are represented as messages.        ║
// ║  Messages are subdivided into content items.                      ║
// ║                                                                   ║
// ║  The framework uses the ChatMessage class from                    ║
// ║  Microsoft.Extensions.AI. All content classes inherit from the    ║
// ║  base AIContent class.                                            ║
// ║                                                                   ║
// ║  Key content types:                                               ║
// ║    • TextContent            – text input/output                   ║
// ║    • DataContent            – binary (image, audio, video)        ║
// ║    • UriContent             – URL pointing at hosted content      ║
// ║    • FunctionCallContent    – tool invocation request             ║
// ║    • FunctionResultContent  – tool invocation result              ║
// ╚═══════════════════════════════════════════════════════════════════╝

namespace MicrosoftAgentFrameworkLesson.ConsoleApp;

public static class Lesson3Program
{
    public static async Task RunAsync()
    {
        var chatClient = AgentSetup.CreateChatClient();
        var agent = AgentSetup.CreateWeatherAgent(chatClient);

        while (true)
        {
            Console.WriteLine("\n══════════════════════════════════════════════════");
            Console.WriteLine("  Lesson 3 — Message Types Demos");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine("  1. ChatMessage Structure           (no API call)");
            Console.WriteLine("  2. TextContent in Agent Responses");
            Console.WriteLine("  3. Inspecting All Content Types");
            Console.WriteLine("  4. Content Types in Streaming");
            Console.WriteLine("  5. Custom Input Messages");
            Console.WriteLine("  A. Run ALL demos");
            Console.WriteLine("  B. Back to Main Menu");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.Write("  Choice: ");

            var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Demo1_ChatMessageStructure.Run();
                    break;
                case "2":
                    await Demo2_TextContentInResponses.RunAsync(agent);
                    break;
                case "3":
                    await Demo3_InspectingAllContentTypes.RunAsync(agent);
                    break;
                case "4":
                    await Demo4_StreamingContentTypes.RunAsync(agent);
                    break;
                case "5":
                    await Demo5_CustomInputMessages.RunAsync(agent);
                    break;
                case "A":
                    Demo1_ChatMessageStructure.Run();
                    await Demo2_TextContentInResponses.RunAsync(agent);
                    await Demo3_InspectingAllContentTypes.RunAsync(agent);
                    await Demo4_StreamingContentTypes.RunAsync(agent);
                    await Demo5_CustomInputMessages.RunAsync(agent);
                    break;
                case "B":
                    return;
                default:
                    Console.WriteLine("  Invalid choice. Please try again.");
                    break;
            }
        }
    }
}
