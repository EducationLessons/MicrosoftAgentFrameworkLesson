using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI;

/// <summary>
/// Demonstrates a Microsoft Agent Framework agent that talks to a DAB MCP endpoint.
/// The agent acts as a "Project Task Manager" backed by a SQL database via DAB.
/// Users can ask to list tasks, add new ones, update them, or delete them.
/// </summary>
public class TodoAgentDemo
{
    public static async Task RunAsync()
    {
        // ── 1. Connect to the DAB MCP endpoint ──────────────────────────────────
        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri("http://localhost:5000/mcp")
        });

        await using var mcpClient = await McpClient.CreateAsync(transport);
        var mcpTools = await mcpClient.ListToolsAsync();

        Console.WriteLine($"[MCP] Connected. {mcpTools.Count} tool(s) loaded from DAB.");
        foreach (var t in mcpTools)
            Console.WriteLine($"  - {t.Name}: {t.Description}");

        // ── 2. Build the AIAgent backed by OpenAI ───────────────────────────────
        var apiKey = Environment.GetEnvironmentVariable("OPEN_AI_KEY")
            ?? throw new InvalidOperationException("OPEN_AI_KEY environment variable is not set.");

        var model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o-mini";

        AIAgent agent = new OpenAIClient(apiKey)
            .GetChatClient(model)
            .AsIChatClient()
            .AsAIAgent(
                name: "TaskManager",
                instructions: """
                    You are a project task manager assistant.
                    You have access to a task database through the available tools.
                    Use the tools to:
                      - List all tasks when asked
                      - Add new tasks when the user provides a title
                      - Update a task's title or completion status when asked
                      - Delete a task by its id when asked
                    Always confirm the action after calling a tool.
                    Keep responses concise and friendly.
                    """,
                tools: [.. mcpTools]);

        // ── 3. Multi-turn interactive loop with AgentSession ────────────────────
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine();
        Console.WriteLine("Task Manager Agent is ready. Type your request or press Enter to quit.");
        Console.WriteLine("──────────────────────────────────────────────────────────────────────");

        while (true)
        {
            Console.Write("You: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                break;

            try
            {
                var response = await agent.RunAsync(input, session);
                Console.WriteLine($"Agent: {response}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR] {ex.GetType().Name}: {ex.Message}");
                if (ex.InnerException is not null)
                    Console.WriteLine($"        Inner: {ex.InnerException.Message}");
                Console.ResetColor();
            }

            Console.WriteLine();
        }

        Console.WriteLine("Session ended.");
    }
}
