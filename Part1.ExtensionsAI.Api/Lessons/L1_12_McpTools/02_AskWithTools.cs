using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class AskWithTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-with-tools", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, [FromKeyedServices("mcp-tools")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The connection must stay open until the model has finished, because the tools use it.
        await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(LearnMcpServer.Address, cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // An McpClientTool is an AIFunction, so it goes into the options like a tool of our own.
        var options = new ChatOptions { Tools = [.. tools] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return Results.Ok(new AskWithToolsResponse(response.Text, ToolCalls.Read(response), response.Usage?.InputTokenCount));
    }
}

public record AskWithToolsResponse(string Answer, string[] ToolCalls, long? InputTokens);
