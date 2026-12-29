// Modelin cevabı token token tahmin ettiğini, her adımdaki en olası adayların olasılıklarıyla gösterir.

using System.ClientModel;
using System.ClientModel.Primitives;
using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.Tokens;

public static class PredictNextToken
{
    private const string Model = "openai/gpt-oss-120b";

    // Bu modeli birçok şirket barındırır ama hepsi olasılıkları döndürmez. Bu sağlayıcı döndürür.
    private readonly static string[] Providers = ["parasail"];

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/predict-next-token", PredictAsync);
    }

    private async static Task<IEnumerable<PredictionStep>> PredictAsync(string text, OpenAIClient openRouterClient)
    {
        // Çağrının JSON gövdesi. "provider", OpenAI istemcisinin bilmediği bir OpenRouter ayarıdır.
        var body = BinaryData.FromObjectAsJson(new
        {
            model = Model,
            messages = new[]
            {
                new { role = "system", content = "Kullanıcının cümlesini birkaç kelimeyle devam ettir." },
                new { role = "user", content = text }
            },
            reasoning_effort = "low",
            logprobs = true,
            top_logprobs = 3,
            provider = new { order = Providers, require_parameters = true }
        });

        ClientResult result = await openRouterClient.GetChatClient(Model).CompleteChatAsync(BinaryContent.Create(body));
        ChatCompletion completion = ModelReaderWriter.Read<ChatCompletion>(result.GetRawResponse().Content)
            ?? throw new InvalidOperationException("OpenRouter boş bir yanıt döndürdü.");

        // Cevabın her token'ı için bir kayıt; modelin yazdığı sırayla.
        return completion.ContentTokenLogProbabilities.Select(token => new PredictionStep(
            ToProbability(token.Token, token.LogProbability),
            token.TopLogProbabilities
                .OrderByDescending(candidate => candidate.LogProbability)
                .Select(candidate => ToProbability(candidate.Token, candidate.LogProbability))));
    }

    // API her olasılığın doğal logaritmasını döndürür. Math.Exp bunu yeniden 0 ile 1 arasında bir sayıya çevirir.
    private static TokenProbability ToProbability(string token, float logProbability)
    {
        return new TokenProbability(token, Math.Round(Math.Exp(logProbability), 3));
    }
}

public record PredictionStep(TokenProbability Chosen, IEnumerable<TokenProbability> MostLikely);

public record TokenProbability(string Token, double Probability);
