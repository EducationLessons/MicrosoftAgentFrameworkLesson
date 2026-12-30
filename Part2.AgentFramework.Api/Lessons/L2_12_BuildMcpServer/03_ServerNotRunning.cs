// MCP sunucusu çalışmadığında hatayı yakalar ve anlaşılır bir yanıt döndürür.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;

public static class ServerNotRunning
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-not-running", CheckAsync);
    }

    private async static Task<IResult> CheckAsync(RoomsMcpServer server, CancellationToken cancellationToken)
    {
        try
        {
            await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
            IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

            return Results.Ok(tools.Select(tool => tool.Name));
        }
        catch (Exception exception) when (exception is HttpRequestException or TimeoutException)
        {
            // HttpRequestException: bağlantı yok ya da hata durum kodu. TimeoutException: zamanında cevap gelmedi.
            // Tool'lar olmadan agent çalıştırılmaz ve model çağrılmaz.
            return Results.Problem("Oda servisine ulaşılamıyor. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
