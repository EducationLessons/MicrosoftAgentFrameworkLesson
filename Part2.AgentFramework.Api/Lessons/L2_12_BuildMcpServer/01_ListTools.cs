// Kendi MCP sunucumuzun sunduğu tool'ları listeler. Model çağrılmaz.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;

public static class ListTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/list-tools", ListAsync);
    }

    private async static Task<ListToolsResponse[]> ListAsync(RoomsMcpServer server, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Ad, açıklama ve şema, sunucudaki C# metotlarından gelir.
        return [.. tools.Select(tool => new ListToolsResponse(tool.Name, tool.Description, tool.JsonSchema))];
    }
}

public record ListToolsResponse(string Name, string Description, object InputSchema);
