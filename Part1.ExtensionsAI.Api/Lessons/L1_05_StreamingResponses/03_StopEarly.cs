// Akışı belirli bir süre sonra durdurur ve o ana kadar gelen kısmi cevabı kullanır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class StopEarly
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stop-early", AskAndStopAsync);
    }

    private async static Task<StopEarlyResponse> AskAndStopAsync(
        string question, int seconds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Zamanlayıcı ya da bağlantısını kesen çağıran tarafından iptal edildi.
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

        // Durdurmadan önce gelen parçalar hâlâ listededir. Token kullanımı ise yoktur.
        ChatResponse partial = updates.ToChatResponse();

        return new StopEarlyResponse(stopped, partial.Text, partial.Usage?.OutputTokenCount);
    }
}

public record StopEarlyResponse(bool Stopped, string Answer, long? OutputTokens);
