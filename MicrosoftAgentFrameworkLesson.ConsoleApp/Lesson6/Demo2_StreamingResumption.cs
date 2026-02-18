using Microsoft.Agents.AI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

/// <summary>
/// DEMO 2 — Streaming with Interruption and Resumption
///
/// Demonstrates how background responses work in streaming mode.
/// Every AgentResponseUpdate carries a ContinuationToken that captures
/// the exact position in the stream. If the connection is interrupted,
/// the stream can be resumed from the last received token.
///
/// Key points:
///   • RunStreamingAsync yields AgentResponseUpdate items, each with a token.
///   • Store the last received update's ContinuationToken before interruption.
///   • Resume by setting options.ContinuationToken and calling RunStreamingAsync again.
///   • When an update's ContinuationToken is null the stream is complete.
/// </summary>
public static class Demo2_StreamingResumption
{
    public static async Task RunAsync(AIAgent agent)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — Streaming with Resumption           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        AgentRunOptions options = new()
        {
            AllowBackgroundResponses = true
        };

        AgentSession session = await agent.CreateSessionAsync();

        const string prompt = "Write a short poem about the ocean and the stars.";
        Console.WriteLine($"Prompt: {prompt}\n");
        Console.WriteLine("Starting stream — will simulate an interruption after a few updates...\n");
        Console.WriteLine("--- Stream output (Phase 1) ---");

        AgentResponseUpdate? lastUpdate = null;
        int updateCount = 0;
        const int interruptAfter = 3; // simulate interruption after receiving 3 updates

        // Phase 1: stream until simulated interruption
        await foreach (var update in agent.RunStreamingAsync(prompt, session, options))
        {
            Console.Write(update.Text);
            lastUpdate = update;
            updateCount++;

            if (updateCount >= interruptAfter)
            {
                Console.WriteLine($"\n\n[Simulated network interruption after {updateCount} update(s)]\n");
                break;
            }
        }

        if (lastUpdate?.ContinuationToken is null)
        {
            // Stream finished before the simulated interruption was triggered
            Console.WriteLine("[Stream already complete — no resumption required]\n");
        }
        else
        {
            // Phase 2: resume from the point of interruption
            Console.WriteLine("[Resuming stream using continuation token...]\n");
            Console.WriteLine("--- Stream output (Phase 2 — resumed) ---");

            options.ContinuationToken = lastUpdate.ContinuationToken;

            await foreach (var update in agent.RunStreamingAsync(session, options))
            {
                Console.Write(update.Text);
            }

            Console.WriteLine("\n\n[Resumed stream completed successfully]");
        }

        Console.WriteLine("\n\n✓ Demo 2 completed successfully!");
    }
}
