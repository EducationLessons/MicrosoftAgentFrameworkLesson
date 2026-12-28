using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class CacheKey
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cache-key", AskAsync);
    }

    private static async Task<CacheKeyResponse> AskAsync(
        string question, string? instructions, string? model, [FromKeyedServices(MissAndHit.ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The key is a hash of the messages and these options. A change in any of them is a new key.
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
