using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 3: Simple Custom ChatHistoryProvider
///
/// ChatHistoryProvider exposes two virtual methods for the common case:
///
///   • ProvideChatHistoryAsync — return stored history before each LLM call
///   • StoreChatHistoryAsync   — persist new messages after each LLM call
///
/// The base class handles merging, source-stamping, error handling and
/// filtering automatically. Overriding only these two methods is the
/// recommended starting point for custom providers.
/// </summary>
public static class Demo3_SimpleCustomProvider
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 3: Simple Custom ChatHistoryProvider ===");
        Console.WriteLine();

        var historyProvider = new SimpleCustomChatHistoryProvider();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Assistant",
                ChatOptions = new() { Instructions = "You are a helpful assistant." },
                ChatHistoryProvider = historyProvider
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

        // Show all messages stored by the custom provider.
        Console.WriteLine($"--- Messages in custom provider: {historyProvider.Messages.Count} ---");
        foreach (var msg in historyProvider.Messages)
        {
            Console.WriteLine($"  [{msg.Role}] {msg.Text}");
        }
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// Custom provider using the simple ProvideChatHistoryAsync / StoreChatHistoryAsync pattern
// ---------------------------------------------------------------------------

/// <summary>
/// A minimal ChatHistoryProvider that overrides only ProvideChatHistoryAsync
/// and StoreChatHistoryAsync. The base class InvokingCoreAsync/InvokedCoreAsync
/// calls these methods and handles merging, source-stamping and error handling.
/// </summary>
public sealed class SimpleCustomChatHistoryProvider : ChatHistoryProvider
{
    private readonly List<ChatMessage> _messages = [];

    /// <summary>Read-only access to stored messages for inspection.</summary>
    public IReadOnlyList<ChatMessage> Messages => _messages;

    /// <summary>
    /// Called by InvokingCoreAsync before the LLM call.
    /// Return all stored history messages — the base class will merge them
    /// with the new request messages and stamp their source automatically.
    /// </summary>
    protected override ValueTask<IEnumerable<ChatMessage>> ProvideChatHistoryAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default) =>
        new(_messages.ToList());

    /// <summary>
    /// Called by InvokedCoreAsync after a successful LLM call.
    /// Persist the new request and response messages so they appear in
    /// subsequent turns. Already-stored history messages are filtered out
    /// by the base class — only truly new messages arrive here.
    /// </summary>
    protected override ValueTask StoreChatHistoryAsync(
        InvokedContext context,
        CancellationToken cancellationToken = default)
    {
        _messages.AddRange(context.RequestMessages);
        if (context.ResponseMessages is not null)
            _messages.AddRange(context.ResponseMessages);

        return default;
    }
}
