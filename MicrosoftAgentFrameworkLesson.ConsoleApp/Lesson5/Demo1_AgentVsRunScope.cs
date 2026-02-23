using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson5;

/// <summary>
/// Demo: Agent vs Run Scope
///
/// Middleware can be scoped in two ways:
///
///   Agent-level  - registered once at construction; applies to every RunAsync call.
///                  Use this for cross-cutting concerns that always apply:
///                  security validation, audit logging, error handling.
///
///   Run-level    - applied only for a specific call; per-request customisation.
///                  NOTE: AgentRunOptions.RunMiddleware is not yet available in
///                  v1.0.0-rc1.  The idiomatic workaround is to build a second
///                  agent that wraps the base agent with the extra middleware
///                  only when needed.
///
/// Execution order when both are active:
///   Agent-level middleware (outermost)
///     Run-level middleware
///       Agent execution
///     Run-level middleware (return)
///   Agent-level middleware (return)
/// </summary>
public static class Demo1_AgentVsRunScope
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Agent vs Run Scope ===");
        Console.WriteLine();

        // -----------------------------------------------------------------------
        // Build the base agent (no middleware yet)
        // -----------------------------------------------------------------------
        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant");

        // -----------------------------------------------------------------------
        // Agent-level middleware: SecurityMiddleware applies to ALL runs.
        // -----------------------------------------------------------------------
        AIAgent agentWithSecurity = baseAgent
            .AsBuilder()
                .Use(runFunc: SecurityMiddleware, runStreamingFunc: null)
            .Build();

        Console.WriteLine("-- Run 1 (agent-level security middleware active) --");
        AgentResponse r1 = await agentWithSecurity.RunAsync(
            "What's the weather in Paris?");
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        Console.WriteLine("-- Run 2 (agent-level security middleware still active) --");
        AgentResponse r2 = await agentWithSecurity.RunAsync(
            "What's the capital of Germany?");
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();

        // -----------------------------------------------------------------------
        // Run-level scope: add DebugMiddleware on top only for this one call.
        // Because AgentRunOptions.RunMiddleware is not in v1.0.0-rc1, we wrap
        // the already-secured agent with an additional layer just for this run.
        // -----------------------------------------------------------------------
        AIAgent debugAgent = agentWithSecurity
            .AsBuilder()
                .Use(runFunc: DebugMiddleware, runStreamingFunc: null)
            .Build();

        Console.WriteLine("-- Run 3 (run-level debug middleware also active) --");
        AgentResponse r3 = await debugAgent.RunAsync(
            "What's the weather in Tokyo?");
        Console.WriteLine($"Agent: {r3.Text}");
        Console.WriteLine();
    }

    // -------------------------------------------------------------------------
    // Agent-level middleware - always active on the agent it is registered on.
    // Simulates a security / validation check on every request.
    // -------------------------------------------------------------------------
    static async Task<AgentResponse> SecurityMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        Console.WriteLine("  [Security] Validating request...");
        AgentResponse response = await innerAgent
            .RunAsync(messages, session, options, cancellationToken)
            .ConfigureAwait(false);
        Console.WriteLine("  [Security] Request completed.");
        return response;
    }

    // -------------------------------------------------------------------------
    // Run-level middleware - added only when extra diagnostics are needed.
    // Logs message counts before and after the agent executes.
    // -------------------------------------------------------------------------
    static async Task<AgentResponse> DebugMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [Debug] Input messages : {messages.Count()}");
        AgentResponse response = await innerAgent
            .RunAsync(messages, session, options, cancellationToken)
            .ConfigureAwait(false);
        Console.WriteLine($"  [Debug] Output messages: {response.Messages.Count}");
        return response;
    }
}
