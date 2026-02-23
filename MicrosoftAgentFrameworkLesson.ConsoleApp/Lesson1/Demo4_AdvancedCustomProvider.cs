using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json.Serialization;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 4: Advanced Custom ChatHistoryProvider
///
/// For full control over the message pipeline, override the higher-level hooks
/// instead of the simple load/store pair:
///
///   • InvokingCoreAsync  — runs before the LLM call; you build the final
///                          message list that reaches the model (prepend history,
///                          stamp messages with their source, etc.)
///   • InvokedCoreAsync   — runs after the LLM call; you decide which messages
///                          to persist (filter out history messages already stored).
///
/// This approach gives you the flexibility to implement custom merging, filtering,
/// summarisation, or any other pre/post processing logic.
/// </summary>
public static class Demo4_AdvancedCustomProvider
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 4: Advanced Custom ChatHistoryProvider ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Assistant",
                ChatOptions = new() { Instructions = "You are a helpful assistant." },
                ChatHistoryProvider = new AdvancedInMemoryChatHistoryProvider()
            });

        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Turn 1 — User: I live in Paris.");
        string r1 = await agent.RunAsync("I live in Paris.", session);
        Console.WriteLine($"Agent: {r1}");
        Console.WriteLine();

        Console.WriteLine("Turn 2 — User: What city do I live in?");
        string r2 = await agent.RunAsync("What city do I live in?", session);
        Console.WriteLine($"Agent: {r2}");
        Console.WriteLine();

        Console.WriteLine("Turn 3 — User: What is the capital of France?");
        string r3 = await agent.RunAsync("What is the capital of France?", session);
        Console.WriteLine($"Agent: {r3}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// Advanced provider implementation
// ---------------------------------------------------------------------------

/// <summary>
/// Advanced ChatHistoryProvider that overrides InvokingCoreAsync and
/// InvokedCoreAsync for explicit control over message merging and storage.
/// </summary>
public sealed class AdvancedInMemoryChatHistoryProvider : ChatHistoryProvider
{
    private readonly ProviderSessionState<State> _sessionState;

    public AdvancedInMemoryChatHistoryProvider(
        Func<AgentSession?, State>? stateInitializer = null,
        string? stateKey = null)
    {
        _sessionState = new ProviderSessionState<State>(
            stateInitializer ?? (_ => new State()),
            stateKey ?? GetType().Name);
    }

    public override string StateKey => _sessionState.StateKey;

    /// <summary>
    /// Prepend stored history to the caller's input messages before the LLM call.
    /// Messages from history are stamped so they can be identified and excluded
    /// from storage later (preventing duplication).
    /// </summary>
    protected override ValueTask<IEnumerable<ChatMessage>> InvokingCoreAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        var history = _sessionState.GetOrInitializeState(context.Session).Messages;

        // Stamp each history message with its source so InvokedCoreAsync can filter it out.
        var stamped = history.Select(m =>
            m.WithAgentRequestMessageSource(
                AgentRequestMessageSourceType.ChatHistory,
                GetType().FullName!));

        // Merge: history comes first, then the new caller input.
        return new(stamped.Concat(context.RequestMessages));
    }

    /// <summary>
    /// After the LLM responds, persist only the new messages (exclude history
    /// that was prepended above to avoid storing duplicates).
    /// </summary>
    protected override ValueTask InvokedCoreAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        if (context.InvokeException is not null)
            return default;

        // Filter out messages that originated from ChatHistory — they are already stored.
        var newRequests = context.RequestMessages.Where(
            m => m.GetAgentRequestMessageSourceType() != AgentRequestMessageSourceType.ChatHistory);

        var state = _sessionState.GetOrInitializeState(context.Session);
        state.Messages.AddRange(newRequests.Concat(context.ResponseMessages ?? []));
        _sessionState.SaveState(context.Session, state);

        return default;
    }

    /// <summary>State stored per session inside AgentSession.state.</summary>
    public sealed class State
    {
        [JsonPropertyName("messages")]
        public List<ChatMessage> Messages { get; set; } = [];
    }
}
