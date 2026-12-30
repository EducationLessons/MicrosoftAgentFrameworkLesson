// Tek bir çalıştırmanın verisi: çağıran oluşturur, middleware ve tool'lar aynı nesneyi okur ve yazar.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.SharedState;

internal sealed class RunInfo
{
    public required string Customer { get; init; }

    public int ToolCalls { get; set; }

    public long ElapsedMilliseconds { get; set; }

    // CurrentRunContext o anki çalıştırmaya aittir. Aynı anda süren iki çalıştırma birbirininkini görmez.
    public static RunInfo? Current => From(AIAgent.CurrentRunContext?.RunOptions);

    public static RunInfo? From(AgentRunOptions? options)
    {
        return options?.AdditionalProperties?.TryGetValue(out RunInfo? info) is true ? info : null;
    }

    public AgentRunOptions ToRunOptions()
    {
        var options = new AgentRunOptions { AdditionalProperties = [] };
        options.AdditionalProperties.Add(this);
        return options;
    }
}
