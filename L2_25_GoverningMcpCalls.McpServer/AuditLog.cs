// Her kararı uygulamanın loglarına yazar. Toolkit kararları yalnızca event olarak yayınlar, kendisi hiçbir yere kaydetmez.

using System.Text.Json;
using AgentGovernance;
using AgentGovernance.Audit;

namespace L2_25_GoverningMcpCalls.McpServer;

internal static partial class AuditLog
{
    public static void WriteDecisionsToLog(this WebApplication app)
    {
        var governance = app.Services.GetRequiredService<GovernanceKernel>();

        // İzin verilen çağrı PolicyCheck, reddedilen çağrı ToolCallBlocked event'i üretir.
        governance.OnEvent(GovernanceEventType.PolicyCheck, decision => Write(app.Logger, "izin", decision));
        governance.OnEvent(GovernanceEventType.ToolCallBlocked, decision => Write(app.Logger, "ret", decision));
    }

    private static void Write(ILogger logger, string decision, GovernanceEvent details)
    {
        string arguments = JsonSerializer.Serialize(details.Data.GetValueOrDefault("arguments"));

        LogDecision(logger, decision, (string)details.Data["tool_name"], arguments, details.PolicyName ?? "(varsayılan ret)", details.AgentId);
    }

    [LoggerMessage(LogLevel.Information, "Karar: {Decision}, tool: {Tool}, argümanlar: {Arguments}, kural: {Rule}, agent: {AgentId}")]
    private static partial void LogDecision(ILogger logger, string decision, string tool, string arguments, string rule, string agentId);
}
