// Kuralları olan MCP sunucusuna bağlantı kurar.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_25_GoverningMcpCalls;

public class GovernedMcpServer(HttpClient httpClient)
{
    // AppHost'taki kaynağın adıdır. Gerçek adresi service discovery bulur.
    private readonly static Uri Address = new("http://governed-mcp-server/mcp");

    public Task<McpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions { Endpoint = Address, TransportMode = HttpTransportMode.StreamableHttp },
            httpClient);

        return McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
    }
}
