// Bir MCP sunucusuna bağlanır ve sunduğu tool'ları model kullanmadan listeler.

using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_McpTools;

public static class ListTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/list-tools", ListAsync);
    }

    // Burada model çağrılmaz. Kodumuz yalnızca sunucuya ne sunduğunu sorar.
    private async static Task<ListToolsResponse[]> ListAsync(CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(LearnMcpServer.Address, cancellationToken);

        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        return [.. tools.Select(tool => new ListToolsResponse(tool.Name, tool.Description, tool.JsonSchema))];
    }
}

public record ListToolsResponse(string Name, string Description, object InputSchema);
