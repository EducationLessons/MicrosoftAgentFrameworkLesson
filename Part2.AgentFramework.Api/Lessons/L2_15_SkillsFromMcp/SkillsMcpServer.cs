// Skill sunucusuna bağlantı kurar ve skill'leri agent'a verecek provider'ı oluşturur.

using Microsoft.Agents.AI;
using ModelContextProtocol.Client;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

// HttpClient, IHttpClientFactory'den gelir; bu yüzden service discovery kullanabilir.
public class SkillsMcpServer(HttpClient httpClient)
{
    // Bu, AppHost'taki kaynağın adıdır. Gerçek adresi service discovery bulur.
    private readonly static Uri Address = new("http://skills-mcp-server/mcp");

    public Task<McpClient> ConnectAsync(CancellationToken cancellationToken)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions { Endpoint = Address, TransportMode = HttpTransportMode.StreamableHttp },
            httpClient);

        // Sunucu cevap vermezse kullanıcı varsayılan 60 saniye boyunca beklememelidir.
        var clientOptions = new McpClientOptions { InitializationTimeout = TimeSpan.FromSeconds(5) };

        return McpClient.CreateAsync(transport, clientOptions, cancellationToken: cancellationToken);
    }

    public static AgentSkillsProviderBuilder CreateSkills(McpClient mcpClient)
    {
        var sourceOptions = new AgentMcpSkillsSourceOptions
        {
            // Sunucu cevaplarını "private" olarak işaretler; bu yüzden cache'in kime ait olduğunu söylemeliyiz.
            // Bu API'nin her kullanıcısı aynı skill'leri görür, yani tek bir anahtar yeterlidir.
            CacheIsolationKeySelector = (_, _) => ValueTask.FromResult("office-assistant")
        };

        return new AgentSkillsProviderBuilder()
            .UseMcpSkills(mcpClient, sourceOptions)
            // Builder'ın kendi cache'ini kapatır. MCP kaynağı, sunucunun verdiği süreye göre kendisi cache'ler.
            .DisableCaching()
            // Sunucu ekibimize ait, bu yüzden skill okumak için onay gerekmez.
            .UseOptions(options =>
            {
                options.DisableLoadSkillApproval = true;
                options.DisableReadSkillResourceApproval = true;
            });
    }
}
