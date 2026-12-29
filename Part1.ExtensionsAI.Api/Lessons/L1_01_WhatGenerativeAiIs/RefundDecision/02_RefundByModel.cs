// Aynı iade kararını kural yazmadan, görevi düz cümlelerle anlatarak üretken yapay zekâ modeline verdirir.

using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.RefundDecision;

public static class RefundByModel
{
    private const string Model = "openai/gpt-6-luna";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/refund-by-model", CheckAsync);
    }

    private async static Task<RefundByModelResponse> CheckAsync(string message, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        // Üretken yapay zekâ: görevi düz cümlelerle anlatırsınız.
        ChatMessage[] messages =
        [
            new SystemChatMessage("Müşteri para iadesi mi istiyor? Yalnızca evet ya da hayır diye cevap ver."),
            new UserChatMessage(message)
        ];

        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync(messages, cancellationToken: cancellationToken);

        return new RefundByModelResponse(completion.Content[0].Text);
    }
}

public record RefundByModelResponse(string Answer);
