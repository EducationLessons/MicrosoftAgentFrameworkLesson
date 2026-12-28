using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature;

public static class CountTokensBeforeTheCall
{
    private const int MaxQuestionTokens = 200;

    // The tokenizer must match the model that you call later. It loads the whole vocabulary, so create it once.
    private static readonly Tokenizer Tokenizer = TiktokenTokenizer.CreateForModel("gpt-6-luna");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/count-tokens-before-the-call", Count);
    }

    private static IResult Count(string? question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Runs on this machine, for free.
        int countedTokens = Tokenizer.CountTokens(question);
        if (countedTokens > MaxQuestionTokens)
        {
            return Results.Problem($"The question has {countedTokens} tokens. The limit is {MaxQuestionTokens}.", statusCode: StatusCodes.Status400BadRequest);
        }

        return Results.Ok(new CountTokensResponse(countedTokens));
    }
}

public record CountTokensResponse(int CountedTokens);
