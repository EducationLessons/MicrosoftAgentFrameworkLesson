using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2;

/// <summary>
/// Demo 2: Simple Custom AIContextProvider
///
/// The simplest way to write a custom provider is to override two methods:
///
///   ProvideAIContextAsync  - Load data and return extra instructions/messages/tools.
///   StoreAIContextAsync    - Extract relevant data from the completed exchange and save.
///
/// Session-specific state (data that is different per conversation) must be
/// stored in the AgentSession via ProviderSessionState&lt;T&gt;, because the same
/// provider instance is shared across all sessions.
///
/// This demo uses a NotesContextProvider that records everything the user says
/// in session state and surfaces it back as context in the next turn.
/// </summary>
public static class Demo2_SimpleProvider
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 2: Simple Custom AIContextProvider ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Assistant",
                ChatOptions = new() { Instructions = "You are a helpful assistant." },
                AIContextProviders = [new NotesContextProvider()],
            });

        // Each call to CreateSessionAsync returns a fresh, independent session.
        AgentSession session = await agent.CreateSessionAsync();

        // Turn 1: the provider stores "My favourite colour is blue."
        Console.WriteLine("User : My favourite colour is blue.");
        AgentResponse r1 = await agent.RunAsync("My favourite colour is blue.", session);
        Console.WriteLine($"Agent: {r1.Text}");
        Console.WriteLine();

        // Turn 2: the provider injects the note from turn 1, so the agent
        // can answer without the conversation history having been sent again.
        Console.WriteLine("User : What is my favourite colour?");
        AgentResponse r2 = await agent.RunAsync("What is my favourite colour?", session);
        Console.WriteLine($"Agent: {r2.Text}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// A simple context provider that records user messages in session state and
// injects them as extra context before each LLM call.
// ---------------------------------------------------------------------------
internal sealed class NotesContextProvider : AIContextProvider
{
    // ProviderSessionState manages per-session storage inside the AgentSession.
    private readonly ProviderSessionState<NotesState> _sessionState;

    public NotesContextProvider() : base(null, null)
    {
        _sessionState = new ProviderSessionState<NotesState>(
            stateInitializer: _ => new NotesState(),
            stateKey: nameof(NotesContextProvider));
    }

    // Must be unique across all providers on the same agent.
    public override string StateKey => _sessionState.StateKey;

    // Called BEFORE the LLM - inject stored notes as an extra message.
    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken cancellationToken = default)
    {
        var state = _sessionState.GetOrInitializeState(context.Session);

        if (state.Notes.Count == 0)
            return ValueTask.FromResult(new AIContext());

        string notesSummary = "Notes from previous turns:\n"
            + string.Join("\n", state.Notes.Select((n, i) => $"  {i + 1}. {n}"));

        Console.WriteLine($"  [NotesContextProvider] Injecting {state.Notes.Count} note(s).");

        return ValueTask.FromResult(new AIContext
        {
            Messages = [new ChatMessage(ChatRole.User, notesSummary)],
        });
    }

    // Called AFTER the LLM - save user messages as notes in session state.
    protected override ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken cancellationToken = default)
    {
        var state = _sessionState.GetOrInitializeState(context.Session);

        // Extract text from every user message in the completed request.
        foreach (ChatMessage msg in context.RequestMessages.Where(m => m.Role == ChatRole.User))
        {
            string text = string.Join("", msg.Contents.OfType<TextContent>().Select(t => t.Text));
            if (!string.IsNullOrWhiteSpace(text))
                state.Notes.Add(text);
        }

        _sessionState.SaveState(context.Session, state);
        Console.WriteLine($"  [NotesContextProvider] Saved. Total notes: {state.Notes.Count}");

        return ValueTask.CompletedTask;
    }

    // The state stored per session.
    public class NotesState
    {
        public List<string> Notes { get; set; } = [];
    }
}
