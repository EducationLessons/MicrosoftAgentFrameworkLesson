// Modelin cevap vermeden önce ne kadar düşüneceğini ReasoningEffort ile ayarlar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class ReasoningEffortLevel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/reasoning-effort-level", AskAsync);
    }

    private async static Task<ReasoningEffortLevelResponse> AskAsync(
        string question, ReasoningEffort effort, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model cevap vermeden önce ne kadar düşünmeli? None, Low, Medium, High ya da ExtraHigh.
        var options = new ChatOptions
        {
            Reasoning = new ReasoningOptions { Effort = effort }
        };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new ReasoningEffortLevelResponse(
            response.Text,
            response.Usage?.OutputTokenCount,
            response.Usage?.ReasoningTokenCount);
    }
}

public record ReasoningEffortLevelResponse(string Answer, long? OutputTokens, long? ReasoningTokens);
