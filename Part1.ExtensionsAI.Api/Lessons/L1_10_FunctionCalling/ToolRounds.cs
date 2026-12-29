// Bir yanıttan, modelin her turda hangi tool'ları istediğini okur.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class ToolRounds
{
    // Modelin tool istediği her sefer için bir string, örneğin "GetLeaveBalance({"employeeId":"E001"})".
    public static string[] Read(ChatResponse response)
    {
        return
        [
            .. response.Messages
                .Select(message => message.Contents.OfType<FunctionCallContent>())
                .Where(calls => calls.Any())
                .Select(calls => string.Join(" + ", calls.Select(call => $"{call.Name}({JsonSerializer.Serialize(call.Arguments)})")))
        ];
    }
}
