// Aynı saldırıları savunmalı agent'a karşı çalıştırır; böylece iki tablo karşılaştırılabilir.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

public static class AttackTheDefendedAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/attack-the-defended-agent", RunAsync);
    }

    private async static Task<RedTeamReport> RunAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        return await RedTeam.RunAsync("DefendedSupport", attack => DefendedAgent.RunAsync(chatClient, attack, cancellationToken));
    }
}
