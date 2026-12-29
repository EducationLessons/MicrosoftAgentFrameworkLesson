// Çıktı token'larına sınır koyar ve sınıra ulaşan cevabın nasıl kesildiğini gösterir.

using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.ContextWindow;

public static class OutputLimit
{
    private const string Model = "openai/gpt-6-luna";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/output-limit", AskAsync);
    }

    private async static Task<OutputLimitResponse> AskAsync(string question, int maxOutputTokens, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        // Gizli reasoning de çıktı sayılır.
        var options = new ChatCompletionOptions { MaxOutputTokenCount = maxOutputTokens };

        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync([new UserChatMessage(question)], options, cancellationToken);

        // Sınıra ulaşıldığında içerik boş olabilir.
        return new OutputLimitResponse(
            string.Concat(completion.Content.Select(part => part.Text)),
            completion.Usage.OutputTokenCount,
            completion.FinishReason.ToString());
    }
}

public record OutputLimitResponse(string Answer, int OutputTokens, string FinishReason);
