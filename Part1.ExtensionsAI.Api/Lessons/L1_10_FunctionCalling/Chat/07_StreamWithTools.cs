// Tool kullanan bir cevabı akış olarak gönderir; metni, tool isteklerini ve sonuçlarını ayrı olaylar yapar.

using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_10_FunctionCalling.Chat;

public static class StreamWithTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-with-tools", (string question, [FromKeyedServices("function-calling")] IChatClient chatClient, CancellationToken cancellationToken) =>
            Results.ServerSentEvents(StreamAsync(question, chatClient, cancellationToken)));
    }

    private async static IAsyncEnumerable<SseItem<string>> StreamAsync(
        string question,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var options = new ChatOptions { Tools = [AIFunctionFactory.Create(GymTool.GetClassSchedule)] };

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, options, cancellationToken))
        {
            // Tek bir akış metni, tool isteğini, sonucunu ve her model çağrısının token'larını taşır.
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
                        yield return new SseItem<string>($"{usage.Details.InputTokenCount} girdi token'ı", "usage");
                        break;
                }
            }
        }
    }
}
