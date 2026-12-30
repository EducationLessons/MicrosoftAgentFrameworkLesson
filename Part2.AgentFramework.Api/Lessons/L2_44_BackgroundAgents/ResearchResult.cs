// İki örneğin de döndürdüğü cevap: sonuç, toplam süre, aramaların zamanı ve ana agent'ın tool çağrıları.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_44_BackgroundAgents;

public record ResearchResult(string Answer, double ElapsedSeconds, Lookup[] Lookups, string[] ToolCalls)
{
    internal static ResearchResult From(AgentResponse response, CityArchive archive)
    {
        return new ResearchResult(
            response.Messages[^1].Text,
            archive.ElapsedSeconds,
            archive.Lookups,
            [.. response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Select(call => call.Name)]);
    }
}
