// Agent'a üç tool'u da verir. Hangi çağrının çalışacağına model değil, MCP sunucusundaki kurallar karar verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_25_GoverningMcpCalls;

public static class AllowOrDeny
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/allow-or-deny", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, GovernedMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Agent kurallardan habersizdir: yasak tool da listededir ve model onu isteyebilir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odaları konusunda yardım et. Bir ya da iki kısa cümleyle cevap ver. Bir tool çağrısı engellenirse bunu açıkça söyle.",
                tools: [.. tools])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        List<AIContent> contents = [.. response.Messages.SelectMany(message => message.Contents)];

        return Results.Ok(new AllowOrDenyResponse(
            response.Text,
            [.. contents.OfType<FunctionCallContent>().Select(call => call.Name)],
            [.. contents.OfType<FunctionResultContent>().Select(result => result.Result)]));
    }
}

public record AllowOrDenyResponse(string Answer, string[] ToolCalls, object?[] ToolResults);
