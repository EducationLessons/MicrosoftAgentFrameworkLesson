using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json.Serialization;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 3: Simple Custom ChatHistoryProvider
///
/// The base class <see cref="ChatHistoryProvider"/> exposes two virtual methods
/// that cover the common case:
///
///   • ProvideChatHistoryAsync  — load history before each LLM call
///   • StoreChatHistoryAsync    — persist new messages after each LLM call
///
/// Overriding only these two methods is the recommended starting point.
/// Session-specific state (the message list) is stored in AgentSession itself
/// via ProviderSessionState&lt;T&gt; so that the provider instance stays stateless
/// and can safely serve multiple concurrent sessions.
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
                ChatHistoryProvider = new SimpleInMemoryChatHistoryProvider()
            });

        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Turn 1 — User: My favourite number is 42.");
        string r1 = await agent.RunAsync("My favourite number is 42.", session);
        Console.WriteLine($"Agent: {r1}");
        Console.WriteLine();

        Console.WriteLine("Turn 2 — User: What is my favourite number?");
        string r2 = await agent.RunAsync("What is my favourite number?", session);
        Console.WriteLine($"Agent: {r2}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// Custom provider implementation (stored in the same file per demo convention)
// ---------------------------------------------------------------------------

/// <summary>
/// A minimal ChatHistoryProvider that stores the full message list in
/// AgentSession state using ProviderSessionState&lt;T&gt;.
/// </summary>
public sealed class SimpleInMemoryChatHistoryProvider : ChatHistoryProvider
{
    private readonly ProviderSessionState<State> _sessionState;

    public SimpleInMemoryChatHistoryProvider(
        Func<AgentSession?, State>? stateInitializer = null,
        string? stateKey = null)
    {
        _sessionState = new ProviderSessionState<State>(
            stateInitializer ?? (_ => new State()),
            stateKey ?? GetType().Name);
    }

    public override string StateKey => _sessionState.StateKey;

    /// <summary>
    /// Called before the LLM invocation. Returns all messages accumulated so far.
    /// </summary>
    protected override ValueTask<IEnumerable<ChatMessage>> ProvideChatHistoryAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default) =>
        new(_sessionState.GetOrInitializeState(context.Session).Messages);

    /// <summary>
    /// Called after the LLM invocation. Appends new request and response messages
    /// to the session state so they are available on the next turn.
    /// </summary>
    protected override ValueTask StoreChatHistoryAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        var state = _sessionState.GetOrInitializeState(context.Session);

        var allNew = context.RequestMessages.Concat(context.ResponseMessages ?? []);
        state.Messages.AddRange(allNew);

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
