// Sağlayıcı MCP sunucusuna ulaşamadığında gelen hatayı yakalar ve anlaşılır bir yanıt döndürür.

using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static partial class ServerNotReachable
{
    // Bu adreste bir MCP sunucusu yok.
    private readonly static Uri WrongAddress = new("https://learn.microsoft.com/api/no-such-mcp");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-not-reachable", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        [FromKeyedServices(HostedMcpChatClient.Key)] IChatClient chatClient, ILogger<Program> logger, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(name: "DocsAssistant", tools: [LearnMcpServer.CreateHostedTool(WrongAddress)])
            .WithTelemetry();

        try
        {
            AgentResponse response = await agent.RunAsync("Microsoft .NET 11'i ne zamana kadar destekliyor?", cancellationToken: cancellationToken);

            return Results.Ok(response.Text);
        }
        catch (ClientResultException exception)
        {
            // Bağlantı hatasını biz değil, sağlayıcı yaşar. Bize model API'sinin bir hatası olarak ulaşır.
            LogProviderError(logger, exception.Status, exception.Message);

            return Results.Problem("Model sağlayıcısı isteği tamamlayamadı. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status502BadGateway);
        }
    }

    [LoggerMessage(LogLevel.Error, "Sağlayıcı {Status} döndürdü: {Message}")]
    private static partial void LogProviderError(ILogger logger, int status, string message);
}
