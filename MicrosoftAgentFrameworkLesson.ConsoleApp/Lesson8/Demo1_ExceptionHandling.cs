using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson8;

/// <summary>
/// Demo: Exception Handling Middleware
///
/// Middleware wraps agent execution in a try-catch so exceptions are caught
/// centrally and converted into graceful fallback AgentResponse objects
/// instead of propagating to callers.
///
/// Stacking pattern used here:
///   ExceptionHandlingMiddleware  <- outermost: registered LAST (.Use order)
///     L- FaultInjectionMiddleware <- inner: throws to simulate failures
///         L- baseAgent
///
/// Because the last .Use() call becomes the outermost wrapper, the exception
/// handler is registered after the fault injector so it runs first and can
/// catch what the inner layer throws.
/// </summary>
public static class Demo1_ExceptionHandling
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Exception Handling Middleware ===");
        Console.WriteLine();

        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant");

        // -- Run 1: normal path ------------------------------------------------
        // Only the exception handler is registered; no fault is injected.
        AIAgent safeAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: ExceptionHandlingMiddleware, runStreamingFunc: null)
            .Build();

        Console.WriteLine("User: What is the capital of France?");
        AgentResponse r1 = await safeAgent.RunAsync("What is the capital of France?");
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // -- Run 2: TimeoutException -------------------------------------------
        // TimeoutFaultMiddleware (inner) throws a TimeoutException.
        // ExceptionHandlingMiddleware (outer) catches it and returns a fallback.
        AIAgent timeoutAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: TimeoutFaultMiddleware, runStreamingFunc: null)      // inner - throws
                .Use(runFunc: ExceptionHandlingMiddleware, runStreamingFunc: null) // outer - catches
            .Build();

        Console.WriteLine("User: [simulated timeout request]");
        AgentResponse r2 = await timeoutAgent.RunAsync("Trigger a timeout");
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();

        // -- Run 3: general Exception ------------------------------------------
        AIAgent crashAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: CrashFaultMiddleware, runStreamingFunc: null)        // inner - throws
                .Use(runFunc: ExceptionHandlingMiddleware, runStreamingFunc: null) // outer - catches
            .Build();

        Console.WriteLine("User: [simulated crash request]");
        AgentResponse r3 = await crashAgent.RunAsync("Trigger a crash");
        Console.WriteLine($"Agent: {r3.Text}");
        Console.WriteLine();
    }

    // -------------------------------------------------------------------------
    // Exception handling middleware - outermost layer.
    // Wraps innerAgent.RunAsync() in a try-catch with typed handlers.
    // Each catch branch returns a synthetic AgentResponse so callers
    // always receive a usable reply, never an unhandled exception.
    // -------------------------------------------------------------------------
    static async Task<AgentResponse> ExceptionHandlingMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        try
        {
            Console.WriteLine("  [ExceptionHandler] Executing agent run...");
            return await innerAgent
                .RunAsync(messages, session, options, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (TimeoutException ex)
        {
            Console.WriteLine($"  [ExceptionHandler] Caught timeout: {ex.Message}");
            return new AgentResponse(
            [
                new ChatMessage(ChatRole.Assistant,
                    "Sorry, the request timed out. Please try again later.")
            ]);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  [ExceptionHandler] Caught invalid operation: {ex.Message}");
            return new AgentResponse(
            [
                new ChatMessage(ChatRole.Assistant,
                    "The operation is not valid in the current state. Please check your input.")
            ]);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [ExceptionHandler] Caught error: {ex.Message}");
            return new AgentResponse(
            [
                new ChatMessage(ChatRole.Assistant,
                    "An error occurred while processing your request.")
            ]);
        }
    }

    // -------------------------------------------------------------------------
    // Fault injection middlewares - inner layers used in the demo to simulate
    // failures without needing a real failing service.
    // -------------------------------------------------------------------------

    static Task<AgentResponse> TimeoutFaultMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
        => throw new TimeoutException("The operation exceeded the 30-second limit.");

    static Task<AgentResponse> CrashFaultMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
        => throw new Exception("Unexpected downstream failure.");
}
