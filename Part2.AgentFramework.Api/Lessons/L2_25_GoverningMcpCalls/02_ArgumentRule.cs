// book_room tool'unu model olmadan çağırır. Aynı tool, "hours" argümanına göre çalışır ya da engellenir.

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Part2.AgentFramework.Api.Lessons.L2_25_GoverningMcpCalls;

public static class ArgumentRule
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/argument-rule", BookAsync);
    }

    private async static Task<ArgumentRuleResponse> BookAsync(int hours, GovernedMcpServer server, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);

        // Kural çağrıyı kimin yaptığına bakmaz: kendi kodumuzun çağrısı da agent'ınki gibi denetlenir.
        CallToolResult result = await mcpClient.CallToolAsync(
            "book_room",
            new Dictionary<string, object?> { ["room"] = "Orman", ["hour"] = 14, ["hours"] = hours },
            cancellationToken: cancellationToken);

        // Engellenen çağrı exception fırlatmaz. IsError değeri true olan normal bir sonuç döner.
        return new ArgumentRuleResponse(
            result.IsError == true,
            string.Join(' ', result.Content.OfType<TextContentBlock>().Select(block => block.Text)));
    }
}

public record ArgumentRuleResponse(bool Blocked, string Text);
