using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Shared;

internal static class AgentExtensions
{
    // ServiceDefaults already exports traces from the source named after the application.
    private static readonly string? SourceName = typeof(AgentExtensions).Assembly.GetName().Name;

    // Records each agent run as an "invoke_agent" span in the trace.
    public static AIAgent WithTelemetry(this AIAgent agent)
    {
        return agent.AsBuilder().UseOpenTelemetry(SourceName).Build();
    }
}
