using Microsoft.Agents.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

/// <summary>
/// DEMO 1 — Non-Streaming Background Response with Polling
///
/// Demonstrates how to start a potentially long-running agent task
/// and poll for completion using a continuation token.
///
/// Key points:
///   • Set AgentRunOptions.AllowBackgroundResponses = true
///   • The initial RunAsync may return immediately (ContinuationToken == null)
///     or may return a token indicating the operation is still in progress.
///   • Poll by setting options.ContinuationToken and calling RunAsync again.
///   • When ContinuationToken is null the operation is complete.
/// </summary>
public static class Demo1_NonStreamingPolling
{
    public static async Task RunAsync(AIAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Non-Streaming Background Response   ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        // Enable background responses in the run options
        AgentRunOptions options = new()
        {
            AllowBackgroundResponses = true
        };

        // A session maintains conversation context across polling calls
        AgentSession session = await agent.CreateSessionAsync();

        const string prompt =
            "Compare object-oriented, functional, and procedural programming paradigms. " +
            "Include pros, cons, and real-world use cases for each.";

        Console.WriteLine($"Prompt: {prompt}\n");
        Console.WriteLine("Sending request (background responses enabled)...\n");

        // Initial call — agent may complete immediately or start a background operation
        AgentResponse response = await agent.RunAsync(prompt, session, options);

        if (response.ContinuationToken is null)
        {
            // Agent completed without needing a background operation
            Console.WriteLine("[Completed immediately — no polling needed]\n");
        }
        else
        {
            // Agent started a background operation; poll until complete
            Console.WriteLine("[Background operation started — polling for completion]\n");
            int pollCount = 0;

            while (response.ContinuationToken is not null)
            {
                pollCount++;
                Console.WriteLine($"  Poll #{pollCount} — waiting 2 seconds before next check...");
                await Task.Delay(TimeSpan.FromSeconds(2));

                // Pass the token from the previous response to continue
                options.ContinuationToken = response.ContinuationToken;
                response = await agent.RunAsync(session, options);
            }

            Console.WriteLine($"\n[Completed after {pollCount} poll(s)]\n");
        }

        Console.WriteLine("Response:\n");
        Console.WriteLine(response.Text);
        Console.WriteLine("\n\n✓ Demo 1 completed successfully!");
    }
}
