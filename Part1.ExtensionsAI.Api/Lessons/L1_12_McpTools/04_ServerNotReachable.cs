using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class ServerNotReachable
{
    // Nothing listens on this port, so the connection fails as it does when a server is down.
    private static readonly Uri WrongAddress = new("http://localhost:5999/mcp");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-not-reachable", ListAsync);
    }

    private static async Task<IResult> ListAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(WrongAddress, cancellationToken);
            IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

            return Results.Ok(tools.Select(tool => tool.Name));
        }
        catch (Exception exception) when (exception is HttpRequestException or TimeoutException)
        {
            // HttpRequestException: no connection, or an error status. TimeoutException: no answer in time.
            return Results.Problem("The documentation server is not reachable. Please try again later.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
