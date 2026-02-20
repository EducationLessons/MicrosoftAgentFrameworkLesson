using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

/// <summary>
/// Demo 1: Connect to the Microsoft Learn hosted MCP server and use the
/// microsoft_docs_search tool to answer documentation questions.
///
/// The MCP server at https://learn.microsoft.com/api/mcp is publicly accessible —
/// no authentication is required.  The agent uses an OpenAI key for its LLM backend.
/// </summary>
public static class Demo1_MicrosoftLearnMCP
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 1: Microsoft Learn Hosted MCP ===");
        Console.WriteLine();

        // 1. Connect to the publicly hosted Microsoft Learn MCP server.
        //    HttpClientTransport supports both SSE and Streamable-HTTP modes.
        Console.WriteLine("Connecting to Microsoft Learn MCP server...");

        await using var mcpClient = await McpClient.CreateAsync(
            new HttpClientTransport(new HttpClientTransportOptions
            {
                Endpoint = new Uri("https://learn.microsoft.com/api/mcp"),
                Name     = "microsoft_learn"
            }));

        // 2. Discover the tools that the remote MCP server exposes.
        //    We only allow the documentation-search tool to narrow scope.
        var allTools = await mcpClient.ListToolsAsync();

        Console.WriteLine($"Tools on server : {string.Join(", ", allTools.Select(t => t.Name))}");

        var docSearchTools = allTools
            .Where(t => t.Name == "microsoft_docs_search")
            .Cast<AITool>()
            .ToList();

        Console.WriteLine($"Tool in use     : microsoft_docs_search");
        Console.WriteLine();

        // 3. Build an AIAgent backed by OpenAI.
        //    The framework automatically adds FunctionInvokingChatClient so the
        //    agent can execute tool calls and feed results back to the model.
        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions:
                    "You answer questions by searching the Microsoft Learn documentation. " +
                    "Always use the microsoft_docs_search tool to retrieve accurate, up-to-date information " +
                    "before formulating your response. Cite the source URLs when available.",
                tools: docSearchTools);

        // 4. Run the agent — single-turn query.
        Console.WriteLine("Sending query to agent...");
        Console.WriteLine("Question: What is the Microsoft Agent Framework and how does it help build AI agents?");
        Console.WriteLine();

        AgentSession session = await agent.CreateSessionAsync();

        var response = await agent.RunAsync(
            "What is the Microsoft Agent Framework and how does it help build AI agents?",
            session);

        Console.WriteLine("Agent Response:");
        Console.WriteLine(response);
        Console.WriteLine();
    }
}
