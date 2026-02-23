using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson6;

/// <summary>
/// Demo: Termination and Guardrails
///
/// Middleware can act as a guardrail that:
///   - SHORT-CIRCUITS before the agent runs (blocked input) - never calls innerAgent.
///   - VALIDATES after the agent runs (blocked output) - truncates or replaces the response.
///
/// Not calling innerAgent.RunAsync() is the "terminate" pattern:
/// the agent execution is completely skipped and the middleware returns
/// its own AgentResponse directly.
/// </summary>
public static class Demo1_Termination
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Termination and Guardrails ===");
        Console.WriteLine();

        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant");

        AIAgent guardedAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: GuardrailMiddleware, runStreamingFunc: null)
            .Build();

        // Normal request - passes guardrail, agent executes.
        Console.WriteLine("User: What's the weather in Seattle?");
        AgentResponse r1 = await guardedAgent.RunAsync("What's the weather in Seattle?");
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // Blocked request - guardrail returns early WITHOUT calling the agent.
        Console.WriteLine("User: What is my password?");
        AgentResponse r2 = await guardedAgent.RunAsync("What is my password?");
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();
    }

    // -------------------------------------------------------------------------
    // Guardrail middleware:
    //   1. Checks input BEFORE calling the agent - returns early if blocked.
    //   2. Checks output AFTER the agent responds - truncates if too long.
    // -------------------------------------------------------------------------
    static async Task<AgentResponse> GuardrailMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        // --- Pre-execution check: block sensitive keywords in input ---
        string lastMessage = messages.LastOrDefault()?.Text?.ToLower() ?? "";
        string[] blockedWords = ["password", "secret", "credentials"];

        foreach (string word in blockedWords)
        {
            if (lastMessage.Contains(word))
            {
                Console.WriteLine($"  [Guardrail] Blocked - input contains '{word}'.");

                // Return a synthetic response WITHOUT calling innerAgent.
                // This is the termination pattern: agent execution is skipped.
                return new AgentResponse(
                [
                    new ChatMessage(ChatRole.Assistant,
                        $"Sorry, I cannot process requests containing '{word}'.")
                ]);
            }
        }

        // Input is clean - call the agent normally.
        AgentResponse response = await innerAgent
            .RunAsync(messages, session, options, cancellationToken)
            .ConfigureAwait(false);

        // --- Post-execution check: truncate excessively long responses ---
        string responseText = response.Messages.LastOrDefault()?.Text ?? "";
        if (responseText.Length > 5000)
        {
            Console.WriteLine("  [Guardrail] Response too long - truncating.");
            return new AgentResponse(
            [
                new ChatMessage(ChatRole.Assistant,
                    responseText.Substring(0, 5000) + "... [truncated]")
            ]);
        }

        return response;
    }
}
