// Bir çağrının gerçekte harcadığı token'ları okur ve dolar cinsinden maliyetini hesaplar.

using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.Tokens;

public static class UsageAndCost
{
    private const string Model = "openai/gpt-6-luna";

    // Bu model için milyon token başına dolar fiyatı, 2026-12-28 tarihinde kontrol edildi. Fiyatlar değişir, yeniden kontrol edin.
    private const decimal InputPrice = 0.10m;
    private const decimal OutputPrice = 0.50m;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/usage-and-cost", AskAsync);
    }

    private async static Task<UsageAndCostResponse> AskAsync(string question, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync([new UserChatMessage(question)], cancellationToken: cancellationToken);

        // Modelin gerçekte kullandığı miktar.
        ChatTokenUsage usage = completion.Usage;
        decimal cost = (usage.InputTokenCount * InputPrice + usage.OutputTokenCount * OutputPrice) / 1_000_000;

        return new UsageAndCostResponse(
            completion.Content[0].Text,
            usage.InputTokenCount,
            usage.OutputTokenCount,
            usage.OutputTokenDetails?.ReasoningTokenCount ?? 0,
            cost);
    }
}

public record UsageAndCostResponse(string Answer, int InputTokens, int OutputTokens, int ReasoningTokens, decimal CostInDollars);
