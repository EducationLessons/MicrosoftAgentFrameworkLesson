using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class StopEarly
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-early", AskAndStopAsync);
    }

    private static async Task<StopEarlyResponse> AskAndStopAsync(
        string question, int seconds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Cancelled by the timer, or by the caller when it disconnects.
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stop.CancelAfter(TimeSpan.FromSeconds(seconds));

        List<ChatResponseUpdate> updates = [];
        bool stopped = false;

        try
        {
            await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(question, cancellationToken: stop.Token))
            {
                updates.Add(update);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            stopped = true;
        }

        // The pieces that arrived before the stop are still in the list. The token usage is not.
        ChatResponse partial = updates.ToChatResponse();

        return new StopEarlyResponse(stopped, partial.Text, partial.Usage?.OutputTokenCount);
    }
}

public record StopEarlyResponse(bool Stopped, string Answer, long? OutputTokens);
