// Mesajlar, talimatlar ya da model değiştiğinde cache anahtarının da değiştiğini gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class CacheKey
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cache-key", AskAsync);
    }

    private async static Task<CacheKeyResponse> AskAsync(
        string question, string? instructions, string? model, [FromKeyedServices(MissAndHit.ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Anahtar, mesajların ve bu seçeneklerin hash'idir. Herhangi birindeki değişiklik yeni bir anahtar demektir.
        var options = new ChatOptions
        {
            Instructions = instructions,
            ModelId = model
        };

        ChatResponse response = await chatClient.GetResponseAsync(question, options, cancellationToken);

        return new CacheKeyResponse(response.RawRepresentation is null, response.ModelId, response.Text);
    }
}

public record CacheKeyResponse(bool FromCache, string? Model, string Answer);
