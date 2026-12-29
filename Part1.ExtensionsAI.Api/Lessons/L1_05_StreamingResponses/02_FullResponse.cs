// Cevabı akış olarak gönderir ve sonunda parçaları birleştirip tam cevabı token kullanımıyla döndürür.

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

    private async static IAsyncEnumerable<SseItem<object>> StreamAnswerAsync(
        string question,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        List<ChatResponseUpdate> updates = [];

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken))
        {
            // Metin içermeyenler dahil her güncellemeyi saklayın: token kullanımı bunlardan birindedir.
            updates.Add(update);

            if (update.Text.Length > 0)
            {
                yield return new SseItem<object>(update.Text, "text");
            }
        }

        // Tüm parçaları, GetResponseAsync'in döndürdüğü ChatResponse ile aynı türde birleştirir.
        ChatResponse response = updates.ToChatResponse();

        yield return new SseItem<object>(
            new FullResponseResult(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount),
            "done");
    }
}

public record FullResponseResult(string Answer, long? InputTokens, long? OutputTokens);
