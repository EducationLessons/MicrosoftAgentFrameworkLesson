using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature;

public static class OutputLimit
{
    private const string Model = "openai/gpt-6-luna";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/output-limit", AskAsync);
    }

    private static async Task<OutputLimitResponse> AskAsync(string question, int maxOutputTokens, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        // Hidden reasoning counts as output too.
        var options = new ChatCompletionOptions { MaxOutputTokenCount = maxOutputTokens };

        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync([new UserChatMessage(question)], options, cancellationToken);

        // The content can be empty when the limit is reached.
        return new OutputLimitResponse(
            string.Concat(completion.Content.Select(part => part.Text)),
            completion.Usage.OutputTokenCount,
            completion.FinishReason.ToString());
    }
}

public record OutputLimitResponse(string Answer, int OutputTokens, string FinishReason);
