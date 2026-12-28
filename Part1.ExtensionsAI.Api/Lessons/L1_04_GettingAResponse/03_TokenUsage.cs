using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class TokenUsage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/token-usage", AskWithUsageAsync);
    }

    private static async Task<TokenUsageResponse> AskWithUsageAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatMessage[] messages =
        [
            new(ChatRole.System, "You are an IT help desk assistant. Answer in at most three short sentences."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        // You pay for these tokens. Usage is null when the provider does not report it.
        UsageDetails? usage = response.Usage;

        return new TokenUsageResponse(
            response.Text,
            usage?.InputTokenCount,
            usage?.OutputTokenCount,
            usage?.TotalTokenCount);
    }
}

public record TokenUsageResponse(string Answer, long? InputTokens, long? OutputTokens, long? TotalTokens);
