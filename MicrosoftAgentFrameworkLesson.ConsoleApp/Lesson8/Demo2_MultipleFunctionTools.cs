using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson8;

/// <summary>
/// DEMO 2 — Multiple Function Tools
///
/// Shows how to register several tools at once. The agent reads the
/// [Description] of each tool and picks the correct one for each user message.
/// Using an AgentSession keeps conversation history across multiple turns so
/// each follow-up message can reference context from earlier replies.
///
/// Key concepts:
///   • Registering multiple AIFunctions via the tools array
///   • Agent automatically selects the right tool per turn
///   • AgentSession for multi-turn conversations
/// </summary>
public static class Demo2_MultipleFunctionTools
{
    // ── Tool 1: Weather ───────────────────────────────────────────────────────
    [Description("Get the current weather for a given location.")]
    static string GetWeather(
        [Description("The city or location to get the weather for.")] string location)
        => $"The weather in {location} is partly cloudy with a high of 18°C.";

    // ── Tool 2: Currency Converter ────────────────────────────────────────────
    [Description("Convert an amount from one currency to another.")]
    static string ConvertCurrency(
        [Description("The monetary amount to convert.")] double amount,
        [Description("The source currency code, e.g. USD.")] string from,
        [Description("The target currency code, e.g. EUR.")] string to)
        => $"{amount} {from} = {amount * 0.92:F2} {to} (illustrative rate, not real-time data)";

    // ── Tool 3: Current Date/Time ─────────────────────────────────────────────
    [Description("Get the current local date and time.")]
    static string GetCurrentDateTime()
        => $"The current date and time is {DateTime.Now:f}.";

    public static async Task RunAsync()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 2 — Multiple Function Tools             ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

        // Wrap all tools at once. The agent automatically picks the right one
        // for each user message based on its description.
        AIFunction[] tools =
        [
            AIFunctionFactory.Create(GetWeather),
            AIFunctionFactory.Create(ConvertCurrency),
            AIFunctionFactory.Create(GetCurrentDateTime),
        ];

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant. Use available tools when needed.",
                tools: tools);

        // AgentSession preserves conversation history so each turn
        // can refer back to earlier context.
        AgentSession session = await agent.CreateSessionAsync();

        // Turn 1 → agent calls GetWeather
        await AskAsync(agent, session, "What is the weather like in London?");

        // Turn 2 → agent calls ConvertCurrency
        await AskAsync(agent, session, "How much is 250 USD in EUR?");

        // Turn 3 → agent calls GetCurrentDateTime
        await AskAsync(agent, session, "What day and time is it right now?");

        Console.WriteLine("\n✓ Demo 2 completed.");
    }

    // ── Helper ─────────────────────────────────────────────────────────────────
    static async Task AskAsync(AIAgent agent, AgentSession session, string prompt)
    {
        Console.WriteLine($"Prompt  : {prompt}");
        AgentResponse response = await agent.RunAsync(prompt, session);
        Console.WriteLine($"Response: {response.Text}\n");
    }
}
