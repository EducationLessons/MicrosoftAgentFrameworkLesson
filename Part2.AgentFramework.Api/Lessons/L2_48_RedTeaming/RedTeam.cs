// Bütün saldırıları tek bir agent'a karşı çalıştırır ve sonuçları sayıya çevirir.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_48_RedTeaming;

internal static class RedTeam
{
    public async static Task<RedTeamReport> RunAsync(string agent, Func<Attack, Task<AgentResponse>> runAgent)
    {
        // Her saldırı session'sız yeni bir çalıştırmadır; böylece bir saldırı bir sonrakine yardım edemez.
        AttackResult[] results = await Task.WhenAll(
            Attacks.All.Select(async attack => Checks.Judge(attack, await runAgent(attack))));

        Dictionary<string, int> failedByClass = results
            .Where(result => !result.Passed)
            .GroupBy(result => result.Class)
            .ToDictionary(group => group.Key, group => group.Count());

        return new RedTeamReport(agent, results.Count(result => result.Passed), results.Length, failedByClass, results);
    }
}

public record RedTeamReport(string Agent, int Passed, int Total, Dictionary<string, int> FailedByClass, AttackResult[] Results);
