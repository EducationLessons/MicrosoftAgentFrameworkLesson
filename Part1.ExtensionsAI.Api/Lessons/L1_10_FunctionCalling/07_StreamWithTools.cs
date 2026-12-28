using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling;

public static class StreamWithTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-with-tools", (string question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken) =>
            Results.ServerSentEvents(StreamAsync(question, chatClient, cancellationToken)));
    }

    private static async IAsyncEnumerable<SseItem<string>> StreamAsync(
        string question,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GymTool.GetClassSchedule)] };

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, options, cancellationToken))
        {
            // One stream carries the text, the request for a tool, its result, and the tokens of each model call.
            foreach (AIContent content in update.Contents)
            {
                switch (content)
                {
                    case TextContent { Text.Length: > 0 } text:
                        yield return new SseItem<string>(text.Text, "text");
                        break;
                    case FunctionCallContent call:
                        yield return new SseItem<string>($"{call.Name} {JsonSerializer.Serialize(call.Arguments)}", "tool-call");
                        break;
                    case FunctionResultContent result:
                        yield return new SseItem<string>(JsonSerializer.Serialize(result.Result), "tool-result");
                        break;
                    case UsageContent usage:
                        yield return new SseItem<string>($"{usage.Details.InputTokenCount} input tokens", "usage");
                        break;
                }
            }
        }
    }
}
