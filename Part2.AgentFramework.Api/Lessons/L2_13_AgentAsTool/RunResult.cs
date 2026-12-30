// Örneklerin ortak yanıt türünü tanımlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_13_AgentAsTool;

// Bir çalıştırmanın cevabı, modelin istediği tool'lar ve bu çalıştırmanın kendi token'ları.
public record RunResult(string Answer, string[] ToolCalls, long? TotalTokens)
{
    public static RunResult From(AgentResponse response)
    {
        IEnumerable<string> calls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(Describe);

        return new RunResult(response.Text, [.. calls], response.Usage?.TotalTokenCount);
    }

    private static string Describe(FunctionCallContent call)
    {
        IEnumerable<string> arguments = call.Arguments?.Select(argument => $"{argument.Key}: {argument.Value}") ?? [];

        return $"{call.Name}({string.Join(", ", arguments)})";
    }
}
