using MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

// ╔═══════════════════════════════════════════════════════════════════╗
// ║  Lesson 6 — Background Responses                                  ║
// ║                                                                   ║
// ║  This lesson demonstrates how to handle long-running agent tasks  ║
// ║  using background responses and continuation tokens.              ║
// ║                                                                   ║
// ║  Key concepts:                                                    ║
// ║    • AgentRunOptions.AllowBackgroundResponses                     ║
// ║    • Continuation tokens for polling completion                   ║
// ║    • Resuming interrupted streams with continuation tokens        ║
// ║    • Exponential backoff polling strategy                         ║
// ╚═══════════════════════════════════════════════════════════════════╝

var agent = BackgroundResponsesSetup.CreateAgent();

while (true)
{
    Console.WriteLine("\n══════════════════════════════════════════════════");
    Console.WriteLine("  Lesson 6 — Background Responses Demos");
    Console.WriteLine("══════════════════════════════════════════════════");
    Console.WriteLine("  1. Non-Streaming Background Response (Polling)");
    Console.WriteLine("  2. Streaming with Interruption & Resumption");
    Console.WriteLine("  3. Polling with Exponential Backoff");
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
                await Demo1_NonStreamingPolling.RunAsync(agent);
                break;
            case "2":
                await Demo2_StreamingResumption.RunAsync(agent);
                break;
            case "3":
                await Demo3_ExponentialBackoffPolling.RunAsync(agent);
                break;
            case "A":
                await Demo1_NonStreamingPolling.RunAsync(agent);
                await Demo2_StreamingResumption.RunAsync(agent);
                await Demo3_ExponentialBackoffPolling.RunAsync(agent);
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
