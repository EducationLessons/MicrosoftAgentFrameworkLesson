using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_06_ChatOptions;

public static class OutputLimit
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/output-limit", AskAsync);
    }

    private static async Task<OutputLimitResponse> AskAsync(
        string question, int maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The limit counts the answer and the hidden reasoning together.
        var options = new ChatOptions { MaxOutputTokens = maxOutputTokens };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        // Length means that the limit cut the answer off.
        bool cutOff = response.FinishReason == ChatFinishReason.Length;

        return new OutputLimitResponse(
            response.Text,
            cutOff,
            response.Usage?.OutputTokenCount,
            response.Usage?.ReasoningTokenCount);
    }
}

public record OutputLimitResponse(string Answer, bool CutOff, long? OutputTokens, long? ReasoningTokens);
