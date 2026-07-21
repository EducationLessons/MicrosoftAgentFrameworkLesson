using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson10;

/// <summary>
/// Lesson 10 — Hosted Tools
/// Demo 1: Simple agent using the hosted Web Search tool so it can answer
/// questions about current events using live information from the web.
/// </summary>
public static class Demo1_WebSearch
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 1: Web Search ===");
        Console.WriteLine();

        // The hosted web search tool requires the OpenAI Responses API.
        AIAgent agent = new OpenAIClient(apiKey)
            .GetResponsesClient()
            .AsIChatClient("gpt-4o-mini")
            .AsAIAgent(
                instructions: "You are a helpful assistant that can search the web for current information.",
                tools: [new HostedWebSearchTool()]);

        Console.WriteLine("Question: What is the current weather in Seattle?");
        Console.WriteLine();

        var response = await agent.RunAsync("What is the current weather in Seattle?");

        Console.WriteLine("Agent Response:");
        Console.WriteLine(response);
        Console.WriteLine();
    }
}
