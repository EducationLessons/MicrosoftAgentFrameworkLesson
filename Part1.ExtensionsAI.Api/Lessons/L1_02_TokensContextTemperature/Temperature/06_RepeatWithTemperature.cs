// Aynı prompt'u birkaç kez göndererek temperature değerinin cevapların çeşitliliğini nasıl etkilediğini gösterir.

using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.Temperature;

public static class RepeatWithTemperature
{
    private const int Runs = 5;

    // Bu model temperature kabul eder. Yeni reasoning modellerinin çoğu etmez.
    private const string DefaultModel = "mistralai/mistral-small-2603";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeat-with-temperature", RepeatAsync);
    }

    private async static Task<RepeatWithTemperatureResponse> RepeatAsync(string prompt, float temperature, OpenAIClient openRouterClient, CancellationToken cancellationToken, string model = DefaultModel)
    {
        ChatClient chatClient = openRouterClient.GetChatClient(model);
        var options = new ChatCompletionOptions { Temperature = temperature };

        var answers = new List<string>();
        for (int run = 0; run < Runs; run++)
        {
            // Her çalıştırma, aynı prompt ve aynı seçeneklerle yapılan yeni bir çağrıdır.
            ChatCompletion completion = await chatClient.CompleteChatAsync([new UserChatMessage(prompt)], options, cancellationToken);
            answers.Add(completion.Content[0].Text);
        }

        return new RepeatWithTemperatureResponse(model, temperature, answers.Distinct().Count(), answers);
    }
}

public record RepeatWithTemperatureResponse(string Model, float Temperature, int DifferentAnswers, IReadOnlyList<string> Answers);
