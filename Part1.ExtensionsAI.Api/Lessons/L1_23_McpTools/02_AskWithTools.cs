// MCP sunucusunun tool'larını modele verir ve soruyu bunların yardımıyla cevaplatır.

using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_McpTools;

public static class AskWithTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-with-tools", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, [FromKeyedServices("mcp-tools")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bağlantı model bitirene kadar açık kalmalıdır, çünkü tool'lar onu kullanır.
        await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(LearnMcpServer.Address, cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // McpClientTool bir AIFunction'dır, bu yüzden kendi tool'umuz gibi options içine eklenir.
        var options = new ChatOptions { Tools = [.. tools] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new AskWithToolsResponse(response.Text, ToolCalls.Read(response), response.Usage?.InputTokenCount));
    }
}

public record AskWithToolsResponse(string Answer, string[] ToolCalls, long? InputTokens);
