// Sunucu bir tool çağrısı sırasında eksik bilgiyi sorar; cevabı bu uygulama kullanıcıdan alıp verir.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

public static class Elicitation
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/elicitation", BookAsync);
    }

    private async static Task<ElicitationResponse> BookAsync(string request, string? organizer, BookingMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        string? serverAsked = null;

        var handlers = new McpClientHandlers
        {
            // Sunucu kullanıcıya bir şey sorduğunda çalışır. Gerçek bir arayüz burada soruyu gösterir ve bir form açar.
            ElicitationHandler = (question, _) =>
            {
                serverAsked = question?.Message;

                // Bu örnekte cevap sorgu parametresinden gelir. Yoksa soru reddedilir; cevabı model uyduramaz.
                return ValueTask.FromResult(organizer is null
                    ? new ElicitResult { Action = "decline" }
                    : new ElicitResult
                    {
                        Action = "accept",
                        Content = new Dictionary<string, JsonElement> { ["name"] = JsonSerializer.SerializeToElement(organizer) }
                    });
            }
        };

        await using McpClient mcpClient = await server.ConnectAsync(handlers, cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odası ayırmada yardım et. Tek kısa cümleyle cevap ver. Yalnızca tool'un döndürdüğü bilgiyi kullan.",
                tools: [.. tools])
            .WithTelemetry();

        // Agent tool'u bir kez çağırır. Soru ve cevap, bu çağrının içinde MCP client ile sunucu arasında gidip gelir.
        AgentResponse response = await agent.RunAsync(request, cancellationToken: cancellationToken);

        // Modelin gönderdiği argümanlarda ad yoktur: adı model değil, kullanıcı verir.
        IEnumerable<string> toolCalls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        return new ElicitationResponse(response.Text, serverAsked, [.. toolCalls]);
    }
}

public record ElicitationResponse(string Answer, string? ServerAsked, string[] ToolCalls);
