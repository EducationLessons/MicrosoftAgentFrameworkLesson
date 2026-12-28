using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature;

public static class RepeatWithTemperature
{
    private const int Runs = 5;

    // This model accepts a temperature. Many newer reasoning models do not.
    private const string DefaultModel = "mistralai/mistral-small-2603";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeat-with-temperature", RepeatAsync);
    }

    private static async Task<RepeatWithTemperatureResponse> RepeatAsync(string prompt, float temperature, OpenAIClient openRouterClient, CancellationToken cancellationToken, string model = DefaultModel)
    {
        ChatClient chatClient = openRouterClient.GetChatClient(model);
        var options = new ChatCompletionOptions { Temperature = temperature };

        var answers = new List<string>();
        for (int run = 0; run < Runs; run++)
        {
            // Every run is a new call with the same prompt and the same options.
            ChatCompletion completion = await chatClient.CompleteChatAsync([new UserChatMessage(prompt)], options, cancellationToken);
            answers.Add(completion.Content[0].Text);
        }

        return new RepeatWithTemperatureResponse(model, temperature, answers.Distinct().Count(), answers);
    }
}

public record RepeatWithTemperatureResponse(string Model, float Temperature, int DifferentAnswers, IReadOnlyList<string> Answers);
