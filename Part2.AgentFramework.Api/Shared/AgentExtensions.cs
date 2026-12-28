using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Shared;

internal static class AgentExtensions
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static string? SourceName = typeof(AgentExtensions).Assembly.GetName().Name;

    // Her agent çalıştırmasını trace içinde bir "invoke_agent" span'i olarak kaydeder.
    public static AIAgent WithTelemetry(this AIAgent agent)
    {
        return agent.AsBuilder().UseOpenTelemetry(SourceName).Build();
    }
}
