// MCP sunucusuna ulaşılamadığında hatayı yakalar ve anlaşılır bir yanıt döndürür.

using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class ServerNotReachable
{
    // Bu portu dinleyen bir şey yok; bağlantı, sunucu kapalıyken olduğu gibi başarısız olur.
    private readonly static Uri WrongAddress = new("http://localhost:5999/mcp");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-not-reachable", ListAsync);
    }

    private async static Task<IResult> ListAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(WrongAddress, cancellationToken);
            IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

            return Results.Ok(tools.Select(tool => tool.Name));
        }
        catch (Exception exception) when (exception is HttpRequestException or TimeoutException)
        {
            // HttpRequestException: bağlantı yok ya da hata durum kodu. TimeoutException: zamanında cevap gelmedi.
            return Results.Problem("Dokümantasyon sunucusuna ulaşılamıyor. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
