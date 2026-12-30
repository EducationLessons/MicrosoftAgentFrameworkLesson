// Toplantı odası MCP sunucusuna bağlantı kurar.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;

// HttpClient, IHttpClientFactory'den gelir; bu yüzden service discovery kullanabilir.
public class RoomsMcpServer(HttpClient httpClient)
{
    // "rooms-mcp-server" gerçek bir makine adı değil, AppHost'taki kaynağın adıdır. Gerçek adresi service discovery bulur.
    private readonly static Uri Address = new("http://rooms-mcp-server/mcp");

    public Task<McpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions { Endpoint = Address, TransportMode = HttpTransportMode.StreamableHttp },
            httpClient);

        // Varsayılan 60 saniyedir. Sunucu cevap vermezse kullanıcı bu kadar beklememelidir.
        var clientOptions = new McpClientOptions { InitializationTimeout = TimeSpan.FromSeconds(5) };

        return McpClient.CreateAsync(transport, clientOptions, cancellationToken: cancellationToken);
    }
}
