using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson2;

/// <summary>
/// Demo 1: Built-in Registration Pattern
///
/// Context providers are registered in ChatClientAgentOptions.AIContextProviders.
/// They run around every agent invocation:
///   - ProvideAIContextAsync  : called BEFORE the LLM - inject instructions/messages/tools.
///   - StoreAIContextAsync    : called AFTER  the LLM - extract and persist relevant data.
///
/// This demo uses a DateTimeContextProvider that injects the current date into
/// every request so the agent always knows what day it is.
/// </summary>
public static class Demo1_BuiltInPattern
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 1: Built-in Registration Pattern ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Assistant",
                ChatOptions = new() { Instructions = "You are a helpful assistant." },
                // Any number of providers can be added - they run in order.
                AIContextProviders = [new DateTimeContextProvider()],
            });

        AgentSession session = await agent.CreateSessionAsync();

        // The agent knows the current date because DateTimeContextProvider
        // injects it as an extra instruction before every RunAsync call.
        Console.WriteLine("User : What is today's date?");
        AgentResponse response = await agent.RunAsync("What is today's date?", session);
        Console.WriteLine($"Agent: {response.Text}");
        Console.WriteLine();
    }
}

// ---------------------------------------------------------------------------
// A minimal AIContextProvider that injects the current UTC date as an
// additional instruction before the LLM is called.
// ---------------------------------------------------------------------------
internal sealed class DateTimeContextProvider : AIContextProvider
{
    // base(null, null) uses the default message filters.
    public DateTimeContextProvider() : base(null, null) { }

    // Every provider must expose a unique key (used for session state storage).
    // This provider does not store session state, but a non-empty key is still required.
    public override string StateKey => nameof(DateTimeContextProvider);

    // Called BEFORE the LLM. Return extra instructions, messages or tools here.
    protected override ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context, CancellationToken cancellationToken = default)
    {
        string extraInstruction = $"Today's date (UTC) is: {DateTime.UtcNow:D}.";
        Console.WriteLine($"  [DateTimeContextProvider] Injecting: \"{extraInstruction}\"");

        return ValueTask.FromResult(new AIContext
        {
            Instructions = extraInstruction,
        });
    }

    // Called AFTER the LLM. Nothing to store for this provider.
    protected override ValueTask StoreAIContextAsync(
        InvokedContext context, CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;
}
