// Oda programı MCP sunucusuna bağlantı kurar ve bir tool'un UI resource adresini okur.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

// HttpClient, IHttpClientFactory'den gelir; bu yüzden service discovery kullanabilir.
public class ScheduleMcpServer(HttpClient httpClient)
{
    // "schedule-mcp-server" gerçek bir makine adı değil, AppHost'taki kaynağın adıdır.
    private readonly static Uri Address = new("http://schedule-mcp-server/mcp");

    public Task<McpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions { Endpoint = Address, TransportMode = HttpTransportMode.StreamableHttp },
            httpClient);

        var clientOptions = new McpClientOptions { InitializationTimeout = TimeSpan.FromSeconds(5) };

        return McpClient.CreateAsync(transport, clientOptions, cancellationToken: cancellationToken);
    }

    // Client tarafında ek bir pakete gerek yoktur: UI bilgisi, tool'un "_meta" alanındaki düz JSON'dur.
    // Tool'un bir UI'ı yoksa null döner.
    public static string? FindUiResourceUri(McpClientTool tool)
    {
        return tool.ProtocolTool.Meta?["ui"]?["resourceUri"]?.GetValue<string>();
    }
}
