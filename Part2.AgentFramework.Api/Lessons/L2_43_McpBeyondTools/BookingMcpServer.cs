// Oda ayırma MCP sunucusuna bağlantı kurar ve her isteğe Authorization header'ını ekler.

using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

// HttpClient, IHttpClientFactory'den gelir; bu yüzden service discovery kullanabilir.
public class BookingMcpServer(HttpClient httpClient, IConfiguration configuration)
{
    // "booking-mcp-server" gerçek bir makine adı değil, AppHost'taki kaynağın adıdır.
    private readonly static Uri Address = new("http://booking-mcp-server/mcp");

    private readonly string _apiKey = configuration["BookingMcp:ApiKey"]
        ?? throw new InvalidOperationException("BookingMcp:ApiKey eksik. Uygulamayı AppHost üzerinden başlatın.");

    public Task<McpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        return ConnectAsync(new McpClientHandlers(), sendKey: true, cancellationToken);
    }

    // Handler'lar, sunucudan client'a gelen istekleri (örneğin elicitation) karşılar.
    public Task<McpClient> ConnectAsync(McpClientHandlers handlers, CancellationToken cancellationToken)
    {
        return ConnectAsync(handlers, sendKey: true, cancellationToken);
    }

    // Yalnızca 04 için: sunucunun anahtarsız isteği reddettiğini gösterir.
    public Task<McpClient> ConnectWithoutKeyAsync(CancellationToken cancellationToken)
    {
        return ConnectAsync(new McpClientHandlers(), sendKey: false, cancellationToken);
    }

    private Task<McpClient> ConnectAsync(McpClientHandlers handlers, bool sendKey, CancellationToken cancellationToken)
    {
        var transportOptions = new HttpClientTransportOptions { Endpoint = Address, TransportMode = HttpTransportMode.StreamableHttp };
        if (sendKey)
        {
            // Bu header, client'ın sunucuya gönderdiği her MCP isteğine eklenir.
            transportOptions.AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {_apiKey}" };
        }

        var clientOptions = new McpClientOptions { Handlers = handlers, InitializationTimeout = TimeSpan.FromSeconds(5) };

        return McpClient.CreateAsync(new HttpClientTransport(transportOptions, httpClient), clientOptions, cancellationToken: cancellationToken);
    }
}
