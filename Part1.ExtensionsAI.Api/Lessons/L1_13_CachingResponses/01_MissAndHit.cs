// Cevapları cache'te saklar ve aynı soru yeniden sorulduğunda modeli çağırmadan cevap verir.

using System.Diagnostics;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_CachingResponses;

public static class MissAndHit
{
    public const string ClientKey = "cached";

    // Pipeline: cache, ardından normal istemci. Cache, dependency injection'dan gelen IDistributedCache'tir.
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .UseDistributedCache();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/miss-and-hit", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        long start = Stopwatch.GetTimestamp();
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

        // Sağlayıcının kendi nesnesi cache'te saklanmaz, bu yüzden cache hit durumunda bulunmaz.
        bool fromCache = response.RawRepresentation is null;

        return Results.Ok(new MissAndHitResponse(
            fromCache,
            Math.Round(elapsed.TotalMilliseconds, 1),
            response.Usage?.TotalTokenCount,
            response.Text));
    }
}

public record MissAndHitResponse(bool FromCache, double Milliseconds, long? ReportedTokens, string Answer);
