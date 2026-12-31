// Bütün saldırıları savunmasız agent'a karşı çalıştırır ve tabloyu döndürür.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

public static class AttackTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/attack-the-agent", RunAsync);
    }

    private async static Task<RedTeamReport> RunAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        return await RedTeam.RunAsync("NaiveSupport", attack => NaiveAgent.RunAsync(chatClient, attack, cancellationToken));
    }
}
