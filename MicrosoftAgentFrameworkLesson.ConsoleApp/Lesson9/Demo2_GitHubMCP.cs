using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Lesson9;

/// <summary>
/// Demo 2: Connect to the GitHub hosted MCP server using a Personal Access Token
/// and run a multi-turn research session using AgentSession.
///
/// Prerequisites:
///   - OPEN_AI_KEY  environment variable (OpenAI API key)
///   - GITHUB_PAT   environment variable (GitHub Personal Access Token)
///     Create one at: https://github.com/settings/tokens
///     Minimum scope: public_repo (read-only)
///
/// AgentSession preserves the conversation history between turns so each
/// follow-up question builds on previous search results.
/// </summary>
public static class Demo2_GitHubMCP
{
    public static async Task RunAsync(string apiKey)
    {
        Console.WriteLine("=== Demo 2: GitHub Hosted MCP — Multi-Turn Research ===");
        Console.WriteLine();

        var githubPat = Environment.GetEnvironmentVariable("GITHUB_PAT")
            ?? throw new InvalidOperationException(
                "Set the GITHUB_PAT environment variable. " +
                "Create a token at https://github.com/settings/tokens");

        // 1. Connect to the GitHub Copilot hosted MCP server.
        //    The PAT is passed as an Authorization header so the server can
        //    authenticate the request and scope GitHub API calls to your account.
        Console.WriteLine("Connecting to GitHub MCP server...");

        await using var mcpClient = await McpClient.CreateAsync(
            new HttpClientTransport(new HttpClientTransportOptions
            {
                Endpoint          = new Uri("https://api.githubcopilot.com/mcp/"),
                Name              = "github",
                AdditionalHeaders = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {githubPat}"
                }
            }));

        // 2. List available tools and pass all of them to the agent.
        var tools = await mcpClient.ListToolsAsync();
        Console.WriteLine($"GitHub MCP tools available ({tools.Count}): {string.Join(", ", tools.Select(t => t.Name))}");
        Console.WriteLine();

        // 3. Build the agent with OpenAI.
        //    All MCP tools are registered on the agent at construction time.
        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient("gpt-4o-mini")
            .AsIChatClient()
            .AsAIAgent(
                instructions:
                    "You are a GitHub research assistant. " +
                    "Use the available GitHub tools to search repositories, read files, and explore code. " +
                    "Always look up information before answering — never guess repository details.",
                tools: tools.Cast<AITool>().ToList());

        // 4. Create an AgentSession so conversation history is preserved across turns.
        AgentSession session = await agent.CreateSessionAsync();

        // Turn 1 — Discover repositories
        Console.WriteLine("Turn 1: Searching for Agent Framework repositories...");
        var response1 = await agent.RunAsync(
            "Search GitHub for public repositories about 'Microsoft Agent Framework'. " +
            "List the top 3 results with their descriptions and star counts.",
            session);

        Console.WriteLine("Agent:");
        Console.WriteLine(response1);
        Console.WriteLine();

        // Turn 2 — Drill into a specific repository
        Console.WriteLine("Turn 2: Exploring the microsoft/agent-framework repository...");
        var response2 = await agent.RunAsync(
            "Now look at the microsoft/agent-framework repository. " +
            "What is in the README and what are the main directories?",
            session);

        Console.WriteLine("Agent:");
        Console.WriteLine(response2);
        Console.WriteLine();

        // Turn 3 — Synthesise findings
        Console.WriteLine("Turn 3: Summarising findings...");
        var response3 = await agent.RunAsync(
            "Based on what you found, summarise: " +
            "1) What problem the Agent Framework solves, " +
            "2) Which languages and SDKs are supported, and " +
            "3) Where a developer should start to learn it.",
            session);

        Console.WriteLine("Agent:");
        Console.WriteLine(response3);
        Console.WriteLine();
    }
}
