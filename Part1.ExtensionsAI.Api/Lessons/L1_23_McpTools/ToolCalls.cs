// Bir yanıttan, modelin istediği tool çağrılarını okur.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_McpTools;

public static class ToolCalls
{
    // Modelin istediği her tool çağrısı için sırayla bir satır.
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
