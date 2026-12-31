// Tool'u çağırır ve sonucun iki parçasını gösterir: düz metin ve sayfanın çizdiği veri. Model çağrılmaz.

using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

public static class CallTheTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/call-the-tool", CallAsync);
    }

    private async static Task<IResult> CallAsync(string? room, ScheduleMcpServer server, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(room))
        {
            return Results.Problem("'room' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        CallToolResult result = await mcpClient.CallToolAsync(
            "show_room_schedule",
            new Dictionary<string, object?> { ["room"] = room },
            cancellationToken: cancellationToken);

        string text = string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
        if (result.IsError is true)
        {
            // Sunucu odayı bulamadı. Hata, sonucun içinde gelir; exception fırlatılmaz.
            return Results.Problem(text, statusCode: StatusCodes.Status404NotFound);
        }

        // Host bu sonucun tamamını "ui/notifications/tool-result" bildirimiyle sayfaya gönderir; sayfa StructuredContent'i çizer.
        return Results.Ok(new CallTheToolResponse(text, result.StructuredContent));
    }
}

public record CallTheToolResponse(string Text, JsonElement? StructuredContent);
