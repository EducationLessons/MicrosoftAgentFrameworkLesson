using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.Text.Json;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 4: Advanced Custom ChatHistoryProvider
///
/// This demo shows how InvokingCoreAsync and InvokedCoreAsync give full control
/// over the message pipeline:
///
///   • InvokingCoreAsync  — stamps history messages with their source so they
///                          can be identified later, then merges them with new input.
///   • InvokedCoreAsync   — filters out already-stored history messages and
///                          persists only new request + response messages.
///
/// This approach prevents duplicate storage and enables custom merging,
/// filtering, or summarisation logic.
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
                ChatHistoryProviderFactory = (_, _) => new ValueTask<ChatHistoryProvider>(new AdvancedInMemoryChatHistoryProvider())
            });

        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Turn 1 — User: I live in Paris.");
        AgentResponse r1 = await agent.RunAsync("I live in Paris.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        Console.WriteLine("Turn 2 — User: What city do I live in?");
        AgentResponse r2 = await agent.RunAsync("What city do I live in?", session);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();

        Console.WriteLine("Turn 3 — User: What is the capital of France?");
        AgentResponse r3 = await agent.RunAsync("What is the capital of France?", session);
        Console.WriteLine($"Agent: {r3.Text}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// Advanced provider implementation
// ---------------------------------------------------------------------------

/// <summary>
/// Advanced ChatHistoryProvider that stamps history messages with their source
/// to prevent duplicate storage across turns.
/// </summary>
public sealed class AdvancedInMemoryChatHistoryProvider : ChatHistoryProvider
{
    private readonly List<ChatMessage> _messages = [];

    /// <summary>
    /// Prepend stored history to the caller's input messages before the LLM call.
    /// Messages from history are stamped so they can be identified and excluded
    /// from storage later (preventing duplication).
    /// </summary>
    protected override ValueTask<IEnumerable<ChatMessage>> InvokingCoreAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        // Stamp each history message with its source so InvokedCoreAsync can filter it out.
        var stamped = _messages.Select(m =>
            m.AsAgentRequestMessageSourcedMessage(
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

        _messages.AddRange(newRequests.Concat(context.ResponseMessages ?? []));

        return default;
    }

    /// <summary>
    /// Serialize provider state for session persistence support.
    /// </summary>
    public override JsonElement Serialize(JsonSerializerOptions? options = null) =>
        JsonSerializer.SerializeToElement(_messages, options);
}
