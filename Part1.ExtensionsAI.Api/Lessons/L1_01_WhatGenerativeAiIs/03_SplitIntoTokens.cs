using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs;

public static class SplitIntoTokens
{
    // Created once and reused, because it has to load the whole vocabulary of the model.
    private static readonly Tokenizer Tokenizer = TiktokenTokenizer.CreateForModel("gpt-oss-120b");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/split-into-tokens", Split);
    }

    private static SplitIntoTokensResponse Split(string text)
    {
        // Runs on this machine, without a model call.
        IReadOnlyList<EncodedToken> tokens = Tokenizer.EncodeToTokens(text, out _);

        return new SplitIntoTokensResponse(
            tokens.Count,
            tokens.Select(token => new TextToken(token.Id, token.Value)));
    }
}

public record SplitIntoTokensResponse(int Count, IEnumerable<TextToken> Tokens);

public record TextToken(int Id, string Text);
