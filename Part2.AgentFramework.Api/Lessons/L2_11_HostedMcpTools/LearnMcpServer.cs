// Microsoft Learn'ün MCP sunucusunu, model sağlayıcısının çağıracağı bir tool olarak tanımlar.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static class LearnMcpServer
{
    // Microsoft'un herkese açık dokümantasyon sunucusu. Hesap ya da anahtar gerektirmez.
    public readonly static Uri Address = new("https://learn.microsoft.com/api/mcp");

    // Burada bağlantı kurulmaz. Bu nesne yalnızca sağlayıcıya "bu sunucuyu kullanabilirsin" der.
    public static HostedMcpServerTool CreateHostedTool(Uri address)
    {
        return new HostedMcpServerTool(serverName: "microsoft_learn", serverAddress: address)
        {
            // Sunucu yalnızca herkese açık dokümanları okur, bu yüzden onay istemiyoruz.
            ApprovalMode = HostedMcpServerToolApprovalMode.NeverRequire
        };
    }
}
