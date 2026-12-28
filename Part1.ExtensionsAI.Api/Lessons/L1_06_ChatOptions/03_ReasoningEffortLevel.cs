using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class ReasoningEffortLevel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/reasoning-effort-level", AskAsync);
    }

    private static async Task<ReasoningEffortLevelResponse> AskAsync(
        string question, ReasoningEffort effort, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // How much should the model think before it answers? None, Low, Medium, High or ExtraHigh.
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
