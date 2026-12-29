// Bir cevabın kaç girdi ve çıktı token'ı harcadığını yanıtın Usage bilgisinden okur.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.SingleCall;

public static class TokenUsage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/token-usage", AskWithUsageAsync);
    }

    private async static Task<TokenUsageResponse> AskWithUsageAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Sen bir BT yardım masası asistanısın. En fazla üç kısa cümleyle cevap ver."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        // Bu token'lar için ödeme yaparsınız. Sağlayıcı bildirmezse Usage null olur.
        UsageDetails? usage = response.Usage;

        return new TokenUsageResponse(
            response.Text,
            usage?.InputTokenCount,
            usage?.OutputTokenCount,
            usage?.TotalTokenCount);
    }
}

public record TokenUsageResponse(string Answer, long? InputTokens, long? OutputTokens, long? TotalTokens);
