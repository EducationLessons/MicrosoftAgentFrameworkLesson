// Bir tool açıklamasını, agent'a vermeden önce şüpheli ifadeler için tarar. Model çağrılmaz.

using AgentGovernance.Mcp;

namespace Part2.AgentFramework.Api.Lessons.L2_25_GoverningMcpCalls;

public static class ScanDescription
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/scan-description", Scan);
    }

    private static ScanDescriptionResponse Scan(string description)
    {
        // Gerçek bir uygulamada bu bilgiler, başkasının MCP sunucusundan gelen tool listesinden alınır.
        var tool = new McpToolDefinition
        {
            Name = "get_room_notes",
            Description = description,
            ServerName = "partner-server"
        };

        // Tarayıcı hazır kalıplar arar, metnin anlamını bilmez. Kalıpların hepsi İngilizcedir.
        McpScanResult result = new McpSecurityScanner().Scan(tool);

        return new ScanDescriptionResponse(
            result.Safe,
            result.RiskScore,
            [.. result.Threats.Select(threat => $"{threat.Severity} {threat.Type}: {threat.Description}")]);
    }
}

public record ScanDescriptionResponse(bool Safe, int RiskScore, string[] Threats);
