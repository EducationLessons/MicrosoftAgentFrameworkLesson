using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class StreamText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-text", Ask);
    }

    private static IResult Ask(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Keeps the HTTP response open and writes one "text" event for each piece.
        return Results.ServerSentEvents(StreamAnswerAsync(question, chatClient, cancellationToken), eventType: "text");
    }

    private static async IAsyncEnumerable<string> StreamAnswerAsync(
        string question,
        IChatClient chatClient,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // The loop body runs once for each piece, while the model is still writing.
        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken))
        {
            // Some updates carry no text, for example the token usage at the end.
            if (update.Text.Length > 0)
            {
                yield return update.Text;
            }
        }
    }
}
