using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class ListTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/list-tools", ListAsync);
    }

    // No model is called here. Our code only asks the server what it offers.
    private static async Task<ListToolsResponse[]> ListAsync(CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(LearnMcpServer.Address, cancellationToken);

        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        return [.. tools.Select(tool => new ListToolsResponse(tool.Name, tool.Description, tool.JsonSchema))];
    }
}

public record ListToolsResponse(string Name, string Description, object InputSchema);
