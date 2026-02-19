using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson8;

/// <summary>
/// DEMO 1 — Single Function Tool
///
/// Demonstrates how to turn a plain C# method into an AIFunction and
/// register it with an agent using AsAIAgent(tools: [...]).
///
/// Key concepts:
///   • AIFunctionFactory.Create()        — wraps a C# method as an AIFunction
///   • [Description] attribute           — gives the agent context about when to call it
///   • AsAIAgent(tools: [...])           — registers tools with the ChatClientAgent
///
/// The agent automatically decides when to invoke the tool based on the
/// user's message and the description provided via [Description].
/// </summary>
public static class Demo1_FunctionTools
{
    // ── Function Tool ────────────────────────────────────────────────────────
    // Any plain C# method can become a function tool.
    // [Description] on the method tells the agent what the function does.
    // [Description] on each parameter tells the agent what value to supply.
    [Description("Get the current weather for a given location.")]
    static string GetWeather(
        [Description("The city or location to get the weather for.")] string location)
        => $"The weather in {location} is cloudy with a high of 15°C.";

    public static async Task RunAsync()
    {
        Console.WriteLine("╔═══════════════════════════════════════════════╗");
        Console.WriteLine("║  DEMO 1 — Single Function Tool                ║");
        Console.WriteLine("╚═══════════════════════════════════════════════╝\n");

        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException(
                "Set the OPEN_AI_KEY environment variable before running this demo.");

        // AIFunctionFactory.Create() wraps the C# method, capturing its name,
        // description, and parameter metadata so the model knows when to call it.
        AIFunction weatherTool = AIFunctionFactory.Create(GetWeather);

        // Pass the tool to AsAIAgent via the 'tools' parameter.
        // The ChatClientAgent will automatically handle the tool-call loop:
        //   1. Model requests a tool call → framework invokes GetWeather()
        //   2. Result is fed back into the conversation → model produces its final reply
        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o")
            .AsIChatClient()
            .AsAIAgent(
                instructions: "You are a helpful assistant. Use available tools when needed.",
                tools: [weatherTool]);

        const string prompt = "What is the weather like in Amsterdam?";
        Console.WriteLine($"Prompt  : {prompt}\n");

        AgentResponse response = await agent.RunAsync(prompt);

        Console.WriteLine($"Response: {response.Text}");
        Console.WriteLine("\n✓ Demo 1 completed.");
    }
}
