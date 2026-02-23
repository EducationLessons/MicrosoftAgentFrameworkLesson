using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 3: Simple Custom ChatHistoryProvider
///
/// The base class <see cref="ChatHistoryProvider"/> requires three abstract methods:
///
///   • InvokingCoreAsync — load/prepend history before each LLM call
///   • InvokedCoreAsync  — persist new messages after each LLM call
///   • Serialize          — serialize provider state for session persistence
///
/// This demo shows a minimal implementation that keeps messages in a list
/// and merges them with incoming requests on each turn.
/// </summary>
public static class Demo3_SimpleCustomProvider
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 3: Simple Custom ChatHistoryProvider ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Assistant",
                ChatOptions = new() { Instructions = "You are a helpful assistant." },
                ChatHistoryProviderFactory = (_, _) => new ValueTask<ChatHistoryProvider>(new SimpleInMemoryChatHistoryProvider())
            });

        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Turn 1 — User: My favourite number is 42.");
        AgentResponse r1 = await agent.RunAsync("My favourite number is 42.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        Console.WriteLine("Turn 2 — User: What is my favourite number?");
        AgentResponse r2 = await agent.RunAsync("What is my favourite number?", session);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// Custom provider implementation (stored in the same file per demo convention)
// ---------------------------------------------------------------------------

/// <summary>
/// A minimal ChatHistoryProvider that stores the full message list in memory.
/// InvokingCoreAsync prepends stored history before each call;
/// InvokedCoreAsync persists new messages after each call.
/// </summary>
public sealed class SimpleInMemoryChatHistoryProvider : ChatHistoryProvider
{
    private readonly List<ChatMessage> _messages = [];

    /// <summary>
    /// Called before the LLM invocation. Returns stored history merged with
    /// the new request messages so the model sees the full conversation.
    /// </summary>
    protected override ValueTask<IEnumerable<ChatMessage>> InvokingCoreAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        // Prepend stored history before the new request messages.
        IEnumerable<ChatMessage> merged = _messages.Concat(context.RequestMessages);
        return new(merged);
    }

    /// <summary>
    /// Called after the LLM invocation. Appends new request and response messages
    /// so they are available on the next turn.
    /// </summary>
    protected override ValueTask InvokedCoreAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        if (context.InvokeException is not null)
            return default;

        _messages.AddRange(context.RequestMessages);
        if (context.ResponseMessages is not null)
            _messages.AddRange(context.ResponseMessages);

        return default;
    }

    /// <summary>
    /// Serialize provider state for session persistence support.
    /// </summary>
    public override JsonElement Serialize(JsonSerializerOptions? options = null) =>
        JsonSerializer.SerializeToElement(_messages, options);
}
