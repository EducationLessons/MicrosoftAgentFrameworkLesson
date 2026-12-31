// Sunucuyu Authorization header'ı ile ve header olmadan çağırır. Model çağrılmaz.

using System.Net;
using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

public static class AuthorizationHeader
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/authorization-header", CallAsync);
    }

    private async static Task<IResult> CallAsync(bool sendKey, BookingMcpServer server, CancellationToken cancellationToken)
    {
        try
        {
            // Header, BookingMcpServer sınıfında AdditionalHeaders ile eklenir.
            await using McpClient mcpClient = sendKey
                ? await server.ConnectAsync(cancellationToken)
                : await server.ConnectWithoutKeyAsync(cancellationToken);

            IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

            return Results.Ok(tools.Select(tool => tool.Name));
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.Unauthorized)
        {
            // Sunucu daha ilk istekte 401 döndürür; bu yüzden bağlantı kurulmaz ve hiçbir tool listelenmez.
            return Results.Problem("MCP sunucusu isteği reddetti: geçerli bir Authorization header'ı yok.", statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
