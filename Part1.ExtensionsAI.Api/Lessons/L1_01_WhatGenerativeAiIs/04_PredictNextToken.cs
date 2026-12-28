using System.ClientModel;
using System.ClientModel.Primitives;
using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;

public static class PredictNextToken
{
    private const string Model = "openai/gpt-oss-120b";

    // Many companies host this model, but not all of them return probabilities. This one does.
    private static readonly string[] Providers = ["parasail"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/predict-next-token", PredictAsync);
    }

    private static async Task<IEnumerable<PredictionStep>> PredictAsync(string text, OpenAIClient openRouterClient)
    {
        // The JSON body of the call. "provider" is an OpenRouter setting that the OpenAI client does not know.
        var body = BinaryData.FromObjectAsJson(new
        {
            model = Model,
            messages = new[]
            {
                new { role = "system", content = "Continue the user's sentence in a few words." },
                new { role = "user", content = text }
            },
            reasoning_effort = "low",
            logprobs = true,
            top_logprobs = 3,
            provider = new { order = Providers, require_parameters = true }
        });

        ClientResult result = await openRouterClient.GetChatClient(Model).CompleteChatAsync(BinaryContent.Create(body));
        ChatCompletion completion = ModelReaderWriter.Read<ChatCompletion>(result.GetRawResponse().Content)
            ?? throw new InvalidOperationException("OpenRouter returned an empty response.");

        // One entry per token of the answer, in the order the model wrote them.
        return completion.ContentTokenLogProbabilities.Select(token => new PredictionStep(
            ToProbability(token.Token, token.LogProbability),
            token.TopLogProbabilities
                .OrderByDescending(candidate => candidate.LogProbability)
                .Select(candidate => ToProbability(candidate.Token, candidate.LogProbability))));
    }

    // The API returns the natural logarithm of each probability. Math.Exp turns it back into a number from 0 to 1.
    private static TokenProbability ToProbability(string token, float logProbability)
    {
        return new TokenProbability(token, Math.Round(Math.Exp(logProbability), 3));
    }
}

public record PredictionStep(TokenProbability Chosen, IEnumerable<TokenProbability> MostLikely);

public record TokenProbability(string Token, double Probability);
