// MCP sunucusunun tool'larından yalnızca izin verdiklerimizi modele sunar.

using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class AllowedTools
{
    // Sunucunun listesi değil, bizim listemiz. Sunucunun sonradan eklediği bir tool dışarıda kalır.
    private readonly static HashSet<string> Allowed = ["microsoft_docs_search"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/allowed-tools", AskAsync);
    }

    private async static Task<AllowedToolsResponse> AskAsync(string question, [FromKeyedServices("mcp-tools")] IChatClient chatClient, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await LearnMcpServer.ConnectAsync(LearnMcpServer.Address, cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Modelin diğer tool'lardan hiç haberi olmaz, bu yüzden onları isteyemez.
        McpClientTool[] allowedTools = [.. tools.Where(tool => Allowed.Contains(tool.Name))];
        var options = new ChatOptions { Tools = [.. allowedTools] };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new AllowedToolsResponse(
            response.Text,
            [.. allowedTools.Select(tool => tool.Name)],
            ToolCalls.Read(response),
            response.Usage?.InputTokenCount);
    }
}

public record AllowedToolsResponse(string Answer, string[] OfferedTools, string[] ToolCalls, long? InputTokens);
