using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson7;

/// <summary>
/// Demo: Result Override Middleware
///
/// Result override middleware intercepts the AgentResponse AFTER the agent
/// has completed and modifies its messages before returning them to the caller.
///
/// Use cases:
///   - Append a disclaimer or footer to every assistant reply.
///   - Enrich responses with metadata (e.g., confidence scores, timestamps).
///   - Replace the output entirely when a specific condition is met.
/// </summary>
public static class Demo1_ResultOverrides
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Result Override Middleware ===");
        Console.WriteLine();

        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful weather assistant.",
                name: "WeatherAssistant");

        // Wrap the agent with the result override middleware.
        AIAgent agentWithOverride = baseAgent
            .AsBuilder()
                .Use(runFunc: ResultOverrideMiddleware, runStreamingFunc: null)
            .Build();

        // The response will have the disclaimer appended by the middleware.
        Console.WriteLine("User: What's the weather in Seattle?");
        AgentResponse response = await agentWithOverride.RunAsync("What's the weather in Seattle?");
        Console.WriteLine($"Agent:\n{response.Text}");
        Console.WriteLine();

        Console.WriteLine("User: Should I bring an umbrella in London today?");
        AgentResponse response2 = await agentWithOverride.RunAsync("Should I bring an umbrella in London today?");
        Console.WriteLine($"Agent:\n{response2.Text}");
        Console.WriteLine();
    }

    // -------------------------------------------------------------------------
    // Result override middleware:
    //   1. Calls innerAgent.RunAsync() to get the actual response.
    //   2. Iterates over response.Messages and appends a disclaimer to every
    //      assistant message.
    //   3. Returns a NEW AgentResponse built from the modified message list.
    // -------------------------------------------------------------------------
    static async Task<AgentResponse> ResultOverrideMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        // Delegate to the real agent first.
        AgentResponse response = await innerAgent
            .RunAsync(messages, session, options, cancellationToken)
            .ConfigureAwait(false);

        // Post-process: append a disclaimer to every assistant message.
        List<ChatMessage> modifiedMessages = response.Messages
            .Select(msg =>
            {
                if (msg.Role == ChatRole.Assistant && msg.Text is not null)
                {
                    Console.WriteLine("  [Override] Appending disclaimer to assistant message.");
                    return new ChatMessage(
                        ChatRole.Assistant,
                        msg.Text + "\n\n_Disclaimer: This information is AI-generated._");
                }

                // Non-assistant messages are returned unchanged.
                return msg;
            })
            .ToList();

        return new AgentResponse(modifiedMessages);
    }
}
