#pragma warning disable MEAI001 // MessageCountingChatReducer is in preview

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 2: Reducing In-Memory History Size with MessageCountingChatReducer
///
/// As a conversation grows, the accumulated history may exceed the model's context
/// window.  Agent Framework provides a built-in reducer that caps the number of
/// messages kept in memory.  When the cap is hit, the oldest messages are trimmed
/// before the next LLM call, keeping token usage bounded.
///
/// MessageCountingChatReducer(N) keeps at most N messages in history.
/// This demo runs more turns than the cap so you can observe the forgetting effect.
/// </summary>
public static class Demo2_HistoryReducer
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 2: Reducing In-Memory History Size ===");
        Console.WriteLine();

        const int maxMessages = 4; // keep only the last 4 messages in history
        Console.WriteLine($"Reducer cap: {maxMessages} messages");
        Console.WriteLine();

        var reducer = new MessageCountingChatReducer(maxMessages);
        var historyProvider = new InMemoryChatHistoryProvider(new InMemoryChatHistoryProviderOptions
        {
            ChatReducer = reducer,
            ReducerTriggerEvent = InMemoryChatHistoryProviderOptions.ChatReducerTriggerEvent.AfterMessageAdded
        });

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

        // Run more turns than the cap so the reducer is forced to trim.
        string[] turns =
        [
            "My favourite colour is blue.",
            "My favourite animal is a fox.",
            "My favourite food is pizza.",
            "My favourite city is Tokyo.",
            "What is my favourite colour?",   // likely forgotten — trimmed by reducer
            "What is my favourite city?",     // should still be in the recent window
        ];

        foreach (var turn in turns)
        {
            Console.WriteLine($"User : {turn}");
            AgentResponse answer = await agent.RunAsync(turn, session);
            Console.WriteLine($"Agent: {answer.Text}");
            Console.WriteLine();
        }

        // Show what the reducer kept in memory.
        var messages = historyProvider.GetMessages(session);
        Console.WriteLine($"--- Messages retained in memory: {messages.Count} (cap was {maxMessages}) ---");
        foreach (var msg in messages)
        {
            string preview = msg.Text is { Length: > 0 }
                ? msg.Text[..int.Min(80, msg.Text.Length)]
                : "(no text content)";
            Console.WriteLine($"  [{msg.Role.Value,10}] {preview}");
        }
        Console.WriteLine();
    }
}
