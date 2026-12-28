using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;

public static class RefundByModel
{
    private const string Model = "openai/gpt-6-luna";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/refund-by-model", CheckAsync);
    }

    private static async Task<RefundByModelResponse> CheckAsync(string message, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        // Generative AI: describe the task in plain words.
        ChatMessage[] messages =
        [
            new SystemChatMessage("Is the customer asking for a refund? Answer only yes or no."),
            new UserChatMessage(message)
        ];

        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync(messages, cancellationToken: cancellationToken);

        return new RefundByModelResponse(completion.Content[0].Text);
    }
}

public record RefundByModelResponse(string Answer);
