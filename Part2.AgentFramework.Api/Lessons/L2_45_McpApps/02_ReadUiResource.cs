// Tool'un gösterdiği UI resource'unu sunucudan okur: bir host, sayfayı çizmeden önce bunu yapar. Model çağrılmaz.

using System.Text.Json.Nodes;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

public static class ReadUiResource
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-ui-resource", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(ScheduleMcpServer server, CancellationToken cancellationToken)
    {
        await using McpClient mcpClient = await server.ConnectAsync(cancellationToken);
        IList<McpClientTool> tools = await mcpClient.ListToolsAsync(cancellationToken: cancellationToken);

        // Adres koda yazılmaz: host onu tool'un "_meta.ui.resourceUri" alanından alır.
        string? uri = tools.Select(ScheduleMcpServer.FindUiResourceUri).FirstOrDefault(found => found is not null);
        if (uri is null)
        {
            return Results.Problem("Sunucuda UI'ı olan bir tool yok.", statusCode: StatusCodes.Status404NotFound);
        }

        // Sayfa, diğer resource'lar gibi "resources/read" ile okunur.
        ReadResourceResult result = await mcpClient.ReadResourceAsync(uri, cancellationToken: cancellationToken);
        TextResourceContents page = result.Contents.OfType<TextResourceContents>().First();

        // MimeType "text/html;profile=mcp-app" ise host metni korumalı bir iframe içinde gösterir.
        return Results.Ok(new ReadUiResourceResponse(page.Uri, page.MimeType, page.Meta, page.Text.Length, page.Text));
    }
}

public record ReadUiResourceResponse(string Uri, string? MimeType, JsonObject? Meta, int HtmlLength, string Html);
