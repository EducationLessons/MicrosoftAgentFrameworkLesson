// Bir metnin, modelin okuduğu parçalara (token'lara) nasıl bölündüğünü gösterir.

using Microsoft.ML.Tokenizers;

namespace Part1.ExtensionsAI.Api.Lessons.L1_01_WhatGenerativeAiIs.Tokens;

public static class SplitIntoTokens
{
    // Modelin tüm sözlüğünü yüklemesi gerektiği için bir kez oluşturulur ve tekrar kullanılır.
    private readonly static Tokenizer Tokenizer = TiktokenTokenizer.CreateForModel("gpt-oss-120b");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/split-into-tokens", Split);
    }

    private static SplitIntoTokensResponse Split(string text)
    {
        // Model çağrısı olmadan bu makinede çalışır.
        IReadOnlyList<EncodedToken> tokens = Tokenizer.EncodeToTokens(text, out _);

        return new SplitIntoTokensResponse(
            tokens.Count,
            tokens.Select(token => new TextToken(token.Id, token.Value)));
    }
}

public record SplitIntoTokensResponse(int Count, IEnumerable<TextToken> Tokens);

public record TextToken(int Id, string Text);
