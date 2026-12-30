// 01 ve 02 numaralı dosyaların ortak yanıtı: cevap, adımlar ve modelin maliyeti.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Concept;

public record RunReport(string Reply, string[] Steps, int ModelCalls, long? InputTokens, long? OutputTokens)
{
    public static RunReport From(AgentResponse response, string[] steps)
    {
        // Her model çağrısı, yanıta bir assistant mesajı ekler.
        int modelCalls = response.Messages.Count(message => message.Role == ChatRole.Assistant);

        return new RunReport(response.Text, steps, modelCalls, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}
