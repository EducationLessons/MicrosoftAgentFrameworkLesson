// MaxOutputTokens ile cevabın uzunluğunu sınırlar ve cevabın kesilip kesilmediğini FinishReason'dan anlar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class OutputLimit
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/output-limit", AskAsync);
    }

    private async static Task<OutputLimitResponse> AskAsync(
        string question, int maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Sınır, cevabı ve gizli reasoning'i birlikte sayar.
        var options = new ChatOptions { MaxOutputTokens = maxOutputTokens };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        // Length, cevabın sınır yüzünden kesildiği anlamına gelir.
        bool cutOff = response.FinishReason == ChatFinishReason.Length;

        return new OutputLimitResponse(
            response.Text,
            cutOff,
            response.Usage?.OutputTokenCount,
            response.Usage?.ReasoningTokenCount);
    }
}

public record OutputLimitResponse(string Answer, bool CutOff, long? OutputTokens, long? ReasoningTokens);
