using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson1;

/// <summary>
/// Demo 1: Built-in Usage Pattern
///
/// AgentSession is the conversation state container used across agent runs.
/// Create a session with CreateSessionAsync() and pass it to every RunAsync()
/// call. The agent automatically loads and updates conversation history across
/// turns using the session's state bag.
/// </summary>
public static class Demo1_BasicSession
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 1: Built-in Usage Pattern ===");
        Console.WriteLine();

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(instructions: "You are a helpful assistant.", name: "Assistant");

        // A single session object threads state through all turns.
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("User : My name is Alice.");
        AgentResponse first = await agent.RunAsync("My name is Alice.", session);
        Console.WriteLine($"Agent: {first.Text}");
        Console.WriteLine();

        // The same session carries the history — the agent remembers "Alice".
        Console.WriteLine("User : What is my name?");
        AgentResponse second = await agent.RunAsync("What is my name?", session);
        Console.WriteLine($"Agent: {second.Text}");
        Console.WriteLine();
    }
}
