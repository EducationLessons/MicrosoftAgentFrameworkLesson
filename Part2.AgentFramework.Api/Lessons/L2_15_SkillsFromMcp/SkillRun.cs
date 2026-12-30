// Agent çalıştıran iki örneğin ortak yanıt türünü tanımlar.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_15_SkillsFromMcp;

// Agent'ın cevabı ve modelin istediği tool'lar.
public record SkillRun(string Answer, string[] ToolCalls)
{
    public static SkillRun From(AgentResponse response)
    {
        IEnumerable<string> calls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        return new SkillRun(response.Text, [.. calls]);
    }
}
