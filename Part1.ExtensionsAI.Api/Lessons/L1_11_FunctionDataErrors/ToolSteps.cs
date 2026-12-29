// Bir yanıttan, modelin tool isteklerini ve gördüğü sonuçları okur.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class ToolSteps
{
    // Modelin ne istediğini ve karşılığında ne aldığını sırayla listeler.
    public static string[] Read(ChatResponse response)
    {
        IEnumerable<string?> steps =
            from message in response.Messages
            from content in message.Contents
            select content switch
            {
                FunctionCallContent call => $"Model {call.Name} çağırıyor: {JsonSerializer.Serialize(call.Arguments)}",
                FunctionResultContent result => $"Model şunu görüyor: {result.Result as string ?? JsonSerializer.Serialize(result.Result)}",
                _ => null
            };

        return [.. steps.OfType<string>()];
    }
}
