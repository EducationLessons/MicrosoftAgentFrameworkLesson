// MCP sunucusunun tool'larını bir agent'a verir ve agent'ı çalıştırır.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;

public static class AskTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-the-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, RoomsMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bağlantı, çalıştırma bitene kadar açık kalmalıdır, çünkü tool'lar onu kullanır.
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // MCP tool'ları, agent'a kendi metotlarımız gibi verilir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odaları konusunda yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.",
                tools: [.. tools])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        IEnumerable<string> toolCalls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        return Results.Ok(new AskTheAgentResponse(response.Text, [.. toolCalls]));
    }
}

public record AskTheAgentResponse(string Answer, string[] ToolCalls);
