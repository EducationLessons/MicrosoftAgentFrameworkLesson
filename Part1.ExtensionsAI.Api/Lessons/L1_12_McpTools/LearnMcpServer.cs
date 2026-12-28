using ModelContextProtocol.Client;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class LearnMcpServer
{
    // Microsoft's public documentation server. It needs no account and no key.
    public static readonly Uri Address = new("https://learn.microsoft.com/api/mcp");

    // One HttpClient for all connections, so they can reuse the open network connection.
    private static readonly HttpClient HttpClient = new(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) });

    public static Task<McpClient> ConnectAsync(Uri address, CancellationToken cancellationToken)
    {
        var transportOptions = new HttpClientTransportOptions
        {
            Endpoint = address,
            TransportMode = HttpTransportMode.StreamableHttp
        };
        var transport = new HttpClientTransport(transportOptions, HttpClient);

        // The default is 60 seconds. That is too long for a user who is waiting.
        var clientOptions = new McpClientOptions { InitializationTimeout = TimeSpan.FromSeconds(10) };

        return McpClient.CreateAsync(transport, clientOptions, cancellationToken: cancellationToken);
    }
}
