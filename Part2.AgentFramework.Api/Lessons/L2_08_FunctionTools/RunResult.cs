using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

// The answer of one run, and the tools that the model asked for, in order.
public record RunResult(string Answer, string[] ToolCalls)
{
    public static RunResult From(AgentResponse response)
    {
        IEnumerable<string> calls = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionCallContent>()
            .Select(call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        return new RunResult(response.Text, [.. calls]);
    }
}
