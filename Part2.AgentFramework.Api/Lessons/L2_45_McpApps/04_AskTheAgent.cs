// Tool'u bir agent'a verir ve agent'ın çağırdığı tool'lardan hangilerinin bir UI'ı olduğunu bulur: host o sayfaları gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

public static class AskTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-the-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, ScheduleMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Agent için bu sıradan bir MCP tool'udur. Model sayfadan haberdar değildir; yalnızca tool'un sonucunu okur.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odaları konusunda yardım et. Tek kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.",
                tools: [.. tools])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Host'un işi buradan sonra başlar: çağrılan her tool için "_meta.ui.resourceUri" alanına bakar.
        IEnumerable<UiToShow> uiToShow =
            from call in response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>()
            join tool in tools on call.Name equals tool.Name
            let uri = ScheduleMcpServer.FindUiResourceUri(tool)
            where uri is not null
            select new UiToShow(call.Name, uri);

        return Results.Ok(new AskTheAgentResponse(response.Text, [.. uiToShow]));
    }
}

public record AskTheAgentResponse(string Answer, UiToShow[] UiToShow);

public record UiToShow(string Tool, string ResourceUri);
