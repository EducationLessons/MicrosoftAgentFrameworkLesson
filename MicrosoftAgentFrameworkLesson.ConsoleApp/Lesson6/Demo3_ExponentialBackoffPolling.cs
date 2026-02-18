using Microsoft.Agents.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

/// <summary>
/// DEMO 3 — Polling with Exponential Backoff
///
/// Demonstrates a production-ready polling strategy that doubles the wait
/// interval on each poll attempt (up to a configurable maximum). This avoids
/// hammering the service while still detecting completion reasonably quickly.
///
/// Key points:
///   • Start with a short poll interval (e.g. 1 second).
///   • Double the delay on each attempt: 1s → 2s → 4s → 8s → 16s → 30s (cap).
///   • Stop polling when ContinuationToken becomes null.
///   • Store continuation tokens persistently in real apps to survive restarts.
/// </summary>
public static class Demo3_ExponentialBackoffPolling
{
    public static async Task RunAsync(AIAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 3 — Polling with Exponential Backoff    ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        AgentRunOptions options = new()
        {
            AllowBackgroundResponses = true
        };

        AgentSession session = await agent.CreateSessionAsync();

        const string prompt =
            "Summarize the key milestones in the history of computing from 1940 to the present day.";

        Console.WriteLine($"Prompt: {prompt}\n");
        Console.WriteLine("Sending request with exponential backoff polling...\n");

        AgentResponse response = await agent.RunAsync(prompt, session, options);

        if (response.ContinuationToken is null)
        {
            Console.WriteLine("[Completed immediately — no polling needed]\n");
        }
        else
        {
            TimeSpan delay = TimeSpan.FromSeconds(1);
            const double maxDelaySeconds = 30.0;
            int pollCount = 0;

            Console.WriteLine("[Background operation started]\n");

            while (response.ContinuationToken is not null)
            {
                pollCount++;
                Console.WriteLine($"  Poll #{pollCount}: waiting {delay.TotalSeconds:F1}s before next check...");
                await Task.Delay(delay);

                options.ContinuationToken = response.ContinuationToken;
                response = await agent.RunAsync(session, options);

                // Double the delay, capped at maxDelaySeconds
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, maxDelaySeconds));
            }

            Console.WriteLine($"\n[Completed after {pollCount} poll(s)]\n");
        }

        Console.WriteLine("Response:\n");
        Console.WriteLine(response.Text);
        Console.WriteLine("\n\n✓ Demo 3 completed successfully!");
    }
}
