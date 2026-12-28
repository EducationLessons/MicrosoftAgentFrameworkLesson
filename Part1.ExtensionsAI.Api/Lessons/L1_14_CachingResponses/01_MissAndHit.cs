using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_CachingResponses;

public static class MissAndHit
{
    public const string ClientKey = "cached";

    // Pipeline: cache, then the normal client. The cache is the IDistributedCache from dependency injection.
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .UseDistributedCache();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/miss-and-hit", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        long start = Stopwatch.GetTimestamp();
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

        // The provider's own object is not stored in the cache, so it is missing on a hit.
        bool fromCache = response.RawRepresentation is null;

        return Results.Ok(new MissAndHitResponse(
            fromCache,
            Math.Round(elapsed.TotalMilliseconds, 1),
            response.Usage?.TotalTokenCount,
            response.Text));
    }
}

public record MissAndHitResponse(bool FromCache, double Milliseconds, long? ReportedTokens, string Answer);
