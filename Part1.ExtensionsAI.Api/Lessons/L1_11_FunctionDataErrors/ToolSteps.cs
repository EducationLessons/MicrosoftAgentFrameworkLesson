using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class ToolSteps
{
    // Lists what the model asked for and what it got back, in order.
    public static string[] Read(ChatResponse response)
    {
        IEnumerable<string?> steps =
            from message in response.Messages
            from content in message.Contents
            select content switch
            {
                FunctionCallContent call => $"Model calls {call.Name} {JsonSerializer.Serialize(call.Arguments)}",
                FunctionResultContent result => $"Model sees: {result.Result as string ?? JsonSerializer.Serialize(result.Result)}",
                _ => null
            };

        return [.. steps.OfType<string>()];
    }
}
