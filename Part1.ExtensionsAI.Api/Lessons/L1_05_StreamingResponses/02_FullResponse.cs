using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class FullResponse
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/full-response", (string question, IChatClient chatClient, CancellationToken cancellationToken) =>
            Results.ServerSentEvents(StreamAnswerAsync(question, chatClient, cancellationToken)));
    }

    private static async IAsyncEnumerable<SseItem<object>> StreamAnswerAsync(
        string question,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        List<ChatResponseUpdate> updates = [];

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken))
        {
            // Keep every update, also the ones without text: one of them holds the token usage.
            updates.Add(update);

            if (update.Text.Length > 0)
            {
                yield return new SseItem<object>(update.Text, "text");
            }
        }

        // Joins all pieces into the same ChatResponse that GetResponseAsync returns.
        ChatResponse response = updates.ToChatResponse();

        yield return new SseItem<object>(
            new FullResponseResult(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount),
            "done");
    }
}

public record FullResponseResult(string Answer, long? InputTokens, long? OutputTokens);
