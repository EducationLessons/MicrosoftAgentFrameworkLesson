using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class ToolCalls
{
    // One line for each tool call that the model asked for, in order.
    public static string[] Read(ChatResponse response)
    {
        return
        [
            .. response.Messages
                .SelectMany(message => message.Contents)
                .OfType<FunctionCallContent>()
                .Select(call => $"{call.Name}({JsonSerializer.Serialize(call.Arguments)})")
        ];
    }
}
