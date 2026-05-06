using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using McpClientClass = ModelContextProtocol.Client.McpClient;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.McpClient;

internal static class McpClientDemo
{
    public static async Task RunAsync(CancellationToken cancellationToken = default)
    {
        // Resolve the MCP server project path.
        // AppContext.BaseDirectory → bin/Debug/net10.0/
        // Four levels up reaches the solution root, then into helloword.mcp/
        var serverProjectPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "helloword.mcp"));

        Console.WriteLine($"Connecting to MCP server at: {serverProjectPath}");

        var transport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "HelloWord MCP Server",
            Command = "dotnet",
            Arguments = ["run", "--project", serverProjectPath],
        });

        await using var client = await McpClientClass.CreateAsync(transport, cancellationToken: cancellationToken);

        await DemoToolsAsync(client, cancellationToken);
        await DemoResourcesAsync(client, cancellationToken);
        await DemoPromptsAsync(client, cancellationToken);
    }

    private static async Task DemoToolsAsync(McpClientClass client, CancellationToken ct)
    {
        Console.WriteLine("\n========== TOOLS ==========");

        var tools = await client.ListToolsAsync(cancellationToken: ct);
        Console.WriteLine($"Found {tools.Count} tool(s):");
        foreach (var tool in tools)
            Console.WriteLine($"  [{tool.Name}] {tool.Description}");

        Console.WriteLine("\n--- Calling get_random_number(min=1, max=50) ---");
        var result = await client.CallToolAsync(
            "get_random_number",
            new Dictionary<string, object?> { ["min"] = 1, ["max"] = 50 },
            cancellationToken: ct);

        foreach (var content in result.Content.OfType<TextContentBlock>())
            Console.WriteLine($"  => {content.Text}");
    }

    private static async Task DemoResourcesAsync(McpClientClass client, CancellationToken ct)
    {
        Console.WriteLine("\n========== RESOURCES ==========");

        var resources = await client.ListResourcesAsync(cancellationToken: ct);
        Console.WriteLine($"Found {resources.Count} resource(s):");
        foreach (var resource in resources)
            Console.WriteLine($"  [{resource.Name}] {resource.Uri}");

        Console.WriteLine("\n--- Reading config://app/settings ---");
        var result = await client.ReadResourceAsync("config://app/settings", cancellationToken: ct);
        foreach (var content in result.Contents)
        {
            if (content is TextResourceContents text)
                Console.WriteLine($"  [{text.MimeType}] {text.Text}");
        }
    }

    private static async Task DemoPromptsAsync(McpClientClass client, CancellationToken ct)
    {
        Console.WriteLine("\n========== PROMPTS ==========");

        var prompts = await client.ListPromptsAsync(cancellationToken: ct);
        Console.WriteLine($"Found {prompts.Count} prompt(s):");
        foreach (var prompt in prompts)
            Console.WriteLine($"  [{prompt.Name}] {prompt.Description}");

        Console.WriteLine("\n--- Getting greeting prompt ---");
        var result = await client.GetPromptAsync("greeting", cancellationToken: ct);
        foreach (var message in result.Messages)
        {
            if (message.Content is TextContentBlock text)
                Console.WriteLine($"  [{message.Role}]: {text.Text}");
            else
                Console.WriteLine($"  [{message.Role}]: [non-text content]");
        }
    }
}
