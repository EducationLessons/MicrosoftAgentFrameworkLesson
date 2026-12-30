// Örneklerin ortak yanıt türünü tanımlar.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_14_AgentSkills;

// Bir çalıştırmanın cevabı, modelin istediği tool'lar ve modele gönderilen toplam token sayısı.
public record SkillRun(string Answer, string[] ToolCalls, long? InputTokens)
{
    public static SkillRun From(AgentResponse response)
    {
        IEnumerable<string> calls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        return new SkillRun(response.Text, [.. calls], response.Usage?.InputTokenCount);
    }
}
