// Microsoft Learn'ün MCP sunucusuna bağlantı kuran yardımcı metodu içerir.

using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class LearnMcpServer
{
    // Microsoft'un herkese açık dokümantasyon sunucusu. Hesap ya da anahtar gerektirmez.
    public readonly static Uri Address = new("https://learn.microsoft.com/api/mcp");

    // Tüm bağlantılar için tek HttpClient; böylece açık ağ bağlantısını yeniden kullanabilirler.
    private readonly static HttpClient HttpClient = new(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) });

    public static Task<McpClient> ConnectAsync(Uri address, CancellationToken cancellationToken)
    {
        var transportOptions = new HttpClientTransportOptions
        {
            Endpoint = address,
            TransportMode = HttpTransportMode.StreamableHttp
        };
        var transport = new HttpClientTransport(transportOptions, HttpClient);

        // Varsayılan 60 saniyedir. Bekleyen bir kullanıcı için bu çok uzundur.
        var clientOptions = new McpClientOptions { InitializationTimeout = TimeSpan.FromSeconds(10) };

        return McpClient.CreateAsync(transport, clientOptions, cancellationToken: cancellationToken);
    }
}
