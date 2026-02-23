using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson3;

/// <summary>
/// Demo: Adding Middleware to Agents (step-by-step)
///
/// Demonstrates all three middleware types on a single agent:
///   1. Agent Run Middleware     - wraps every RunAsync call
///   2. Function Calling Middleware - wraps every tool/function call
///   3. IChatClient Middleware   - wraps every raw LLM inference call
///
/// Each middleware logs [before] and [after] so you can see the order
/// in which they execute relative to each other and the agent itself.
/// </summary>
public static class Demo1_DefiningMiddleware
{
    // -----------------------------------------------------------------------
    // Step 1: A simple tool the agent can call
    // -----------------------------------------------------------------------
    [Description("Returns the current local date and time.")]
    static string GetDateTime() => DateTimeOffset.Now.ToString("f");

    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo: Adding Middleware to Agents ===");
        Console.WriteLine();

        // -----------------------------------------------------------------------
        // Step 1: Create the base agent with a function tool
        // -----------------------------------------------------------------------
        AIAgent baseAgent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant",
                tools: [AIFunctionFactory.Create(GetDateTime, name: nameof(GetDateTime))]);

        // -----------------------------------------------------------------------
        // Steps 2-7: Wrap the agent with all three middleware types
        // -----------------------------------------------------------------------

        // (A) Wrap the IChatClient with chat-client middleware BEFORE creating the agent.
        //     Use the clientFactory overload so middleware sits at the IChatClient level.
        AIAgent agentWithChatClientMiddleware = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant.",
                name: "Assistant",
                tools: [AIFunctionFactory.Create(GetDateTime, name: nameof(GetDateTime))]);

        // (B) Add agent-run and function-calling middleware on top via AsBuilder().
        AIAgent middlewareEnabledAgent = baseAgent
            .AsBuilder()
                .Use(runFunc: AgentRunMiddleware, runStreamingFunc: AgentRunStreamingMiddleware)
                .Use(FunctionCallingMiddleware)
            .Build();

        // -----------------------------------------------------------------------
        // Run the agent - all three middleware layers fire in sequence
        // -----------------------------------------------------------------------
        Console.WriteLine("User: What is the current time?");
        Console.WriteLine();
        AgentResponse response = await middlewareEnabledAgent.RunAsync(
            "What is the current time?");

        Console.WriteLine();
        Console.WriteLine($"Agent: {response.Text}");
        Console.WriteLine();
    }

    // =========================================================================
    // Middleware implementations
    // =========================================================================

    // -----------------------------------------------------------------------
    // Agent Run Middleware (Step 2-3)
    // Intercepts every RunAsync() call. Inspect messages in, AgentResponse out.
    // -----------------------------------------------------------------------
    static async Task<AgentResponse> AgentRunMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [AgentRunMiddleware]  -> Input messages : {messages.Count()}");

        AgentResponse response = await innerAgent
            .RunAsync(messages, session, options, cancellationToken)
            .ConfigureAwait(false);

        Console.WriteLine($"  [AgentRunMiddleware]  <- Output messages: {response.Messages.Count}");

        return response;
    }

    // -----------------------------------------------------------------------
    // Agent Run Streaming Middleware (paired with AgentRunMiddleware above)
    // Intercepts RunStreamingAsync() calls; yields updates as they arrive.
    // -----------------------------------------------------------------------
    static async IAsyncEnumerable<AgentResponseUpdate> AgentRunStreamingMiddleware(
        IEnumerable<ChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [StreamingMiddleware] -> Input messages : {messages.Count()}");

        List<AgentResponseUpdate> updates = [];
        await foreach (AgentResponseUpdate update in
            innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            updates.Add(update);
            yield return update;
        }

        Console.WriteLine($"  [StreamingMiddleware] <- Total updates  : {updates.Count}");
    }

    // -----------------------------------------------------------------------
    // Function Calling Middleware (Step 4-5)
    // Intercepts every tool/function invocation the agent makes.
    // Must call `next` to actually execute the function (unless terminating).
    // -----------------------------------------------------------------------
    static async ValueTask<object?> FunctionCallingMiddleware(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [FuncMiddleware]      -> Calling: {context.Function.Name}");

        object? result = await next(context, cancellationToken);

        Console.WriteLine($"  [FuncMiddleware]      <- Result : {result}");

        return result;
    }

    // -----------------------------------------------------------------------
    // IChatClient Middleware (Step 6-7)
    // Intercepts the raw call to the LLM inference service.
    // Registered via AsBuilder().Use() on the IChatClient before agent creation.
    // -----------------------------------------------------------------------
    static async Task<ChatResponse> ChatClientMiddleware(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options,
        IChatClient innerChatClient,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"  [ChatClientMiddleware]-> Sending {messages.Count()} messages to LLM");

        ChatResponse response = await innerChatClient
            .GetResponseAsync(messages, options, cancellationToken);

        Console.WriteLine($"  [ChatClientMiddleware]<- Received {response.Messages.Count} message(s)");

        return response;
    }
}
