// Sunucunun tool'larını listeler ve her tool'un "_meta" alanını gösterir. Model çağrılmaz.

using System.Text.Json.Nodes;
using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

public static class ToolWithUi
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tool-with-ui", ListAsync);
    }

    private async static Task<ToolWithUiResponse[]> ListAsync(ScheduleMcpServer server, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Tool sıradan bir MCP tool'udur. Tek fark "_meta.ui" alanıdır: host, göstereceği sayfanın adresini oradan okur.
        return [.. tools.Select(tool => new ToolWithUiResponse(tool.Name, tool.Description, tool.ProtocolTool.Meta))];
    }
}

public record ToolWithUiResponse(string Name, string Description, JsonObject? Meta);
