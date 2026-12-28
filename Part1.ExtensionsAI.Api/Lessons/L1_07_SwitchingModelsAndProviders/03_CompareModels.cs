using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_07_SwitchingModelsAndProviders;

public static class CompareModels
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-models", CompareAsync);
    }

    private static async Task<ModelResult[]> CompareAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The same question goes to every model at the same time.
        return await Task.WhenAll(VendorModels.All.Select(model => AskAsync(model, question, chatClient, cancellationToken)));
    }

    private static async Task<ModelResult> AskAsync(string model, string question, IChatClient chatClient, CancellationToken cancellationToken)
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
