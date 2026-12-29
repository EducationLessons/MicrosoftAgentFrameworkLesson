// Bir sorunun token sayısını modeli çağırmadan önce hesaplar ve çok uzun soruları reddeder.

using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.Tokens;

public static class CountTokensBeforeTheCall
{
    private const int MaxQuestionTokens = 200;

    // Tokenizer, sonra çağıracağınız modelle eşleşmelidir. Tüm sözlüğü yüklediği için bir kez oluşturun.
    private readonly static Tokenizer Tokenizer = TiktokenTokenizer.CreateForModel("gpt-6-luna");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/count-tokens-before-the-call", Count);
    }

    private static IResult Count(string? question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bu makinede, ücretsiz çalışır.
        int countedTokens = Tokenizer.CountTokens(question);
        if (countedTokens > MaxQuestionTokens)
        {
            return Results.Problem($"Soru {countedTokens} token içeriyor. Sınır {MaxQuestionTokens}.", statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.Ok(new CountTokensResponse(countedTokens));
    }
}

public record CountTokensResponse(int CountedTokens);
