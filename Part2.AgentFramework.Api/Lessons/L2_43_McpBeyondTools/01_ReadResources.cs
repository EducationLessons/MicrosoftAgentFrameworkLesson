// Sunucunun resource'larını listeler, birini okur ve metnini agent'a bağlam olarak verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

public static class ReadResources
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-resources", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(string? room, string? question, BookingMcpServer server, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'room' ve 'question' sorgu parametreleri zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);

        // Sabit adresli resource'lar ve şablonlar iki ayrı listedir.
        IList<McpClientResource> resources = await mcpClient.ListResourcesAsync(cancellationToken: cancellationToken);
        IList<McpClientResourceTemplate> templates = await mcpClient.ListResourceTemplatesAsync(cancellationToken: cancellationToken);

        ReadResourceResult rules;
        try
        {
            // Resource'u model değil, bu kod okur: şablondaki {room} yerine oda adı konur.
            rules = await mcpClient.ReadResourceAsync(
                "rooms://{room}/rules",
                new Dictionary<string, object?> { ["room"] = room },
                cancellationToken: cancellationToken);
        }
        catch (McpException)
        {
            // Sunucu bu adreste bir resource bulamadı. Bağlam olmadan model çağrılmaz.
            return Results.Problem($"'{room}' odasının kuralları bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        }

        AIAgent agent = chatClient
            .AsAIAgent(name: "RoomAssistant", instructions: "Soruyu yalnızca verilen oda kurallarına göre, tek kısa cümleyle cevapla.")
            .WithTelemetry();

        // ToAIContents, MCP içeriğini agent'ın anladığı türe çevirir. Kurallar sorunun önüne eklenir.
        var message = new ChatMessage(ChatRole.User, [.. rules.Contents.ToAIContents(), new TextContent(question)]);
        AgentResponse response = await agent.RunAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new ReadResourcesResponse(
            [.. resources.Select(resource => resource.Uri)],
            [.. templates.Select(template => template.UriTemplate)],
            string.Concat(rules.Contents.OfType<TextResourceContents>().Select(content => content.Text)),
            response.Text));
    }
}

public record ReadResourcesResponse(string[] Resources, string[] Templates, string RulesRead, string Answer);
