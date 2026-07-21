using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson10;

/// <summary>
/// Lesson 10 — Hosted Tools
/// Demo 2: Simple agent using the hosted Code Interpreter tool so it can write
/// and execute code in a sandboxed environment to solve problems.
/// </summary>
public static class Demo2_CodeInterpreter
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 2: Code Interpreter ===");
        Console.WriteLine();

        // The hosted code interpreter tool requires the OpenAI Responses API.
        AIAgent agent = new OpenAIClient(apiKey)
            .GetResponsesClient()
            .AsIChatClient("gpt-4o-mini")
            .AsAIAgent(
                instructions: "You are a helpful assistant that can write and execute Python code.",
                tools: [new HostedCodeInterpreterTool()]);

        Console.WriteLine("Question: Calculate the factorial of 100 using code.");
        Console.WriteLine();

        var response = await agent.RunAsync("Calculate the factorial of 100 using code.");

        Console.WriteLine("Agent Response:");
        Console.WriteLine(response);
        Console.WriteLine();
    }
}
