// Agent'a, model sağlayıcısının kendisinin çağırdığı bir MCP sunucusu verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static class AskHostedServer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-hosted-server", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string? question, [FromKeyedServices(HostedMcpChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // MCP client yok, tool listesi yok. Agent yalnızca sunucunun adını ve adresini bilir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "DocsAssistant",
                instructions: "Önce Microsoft dokümantasyonunda ara, sonra tek bir kısa cümleyle cevapla.",
                tools: [LearnMcpServer.CreateHostedTool(LearnMcpServer.Address)])
            .WithTelemetry();

        // Tek istek: arama ve cevap, sağlayıcının tarafında bu satırın içinde gerçekleşir.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AskHostedServerResponse(response.Text));
    }
}

public record AskHostedServerResponse(string Answer);
