// Aynı soruyu birkaç modele aynı anda sorar; sürelerini, token'larını ve cevaplarını karşılaştırır.

using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders.SeveralModels;

public static class CompareModels
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-models", CompareAsync);
    }

    private async static Task<ModelResult[]> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Aynı soru aynı anda her modele gider.
        return await Task.WhenAll(VendorModels.All.Select(model => AskAsync(model, question, chatClient, cancellationToken)));
    }

    private async static Task<ModelResult> AskAsync(string model, string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var options = new ChatOptions { ModelId = model };
        long start = Stopwatch.GetTimestamp();

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new ModelResult(
            response.ModelId,
            (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount,
            response.Usage?.ReasoningTokenCount,
            response.Text);
    }
}

public record ModelResult(string? Model, long Milliseconds, long? InputTokens, long? OutputTokens, long? ReasoningTokens, string Answer);
