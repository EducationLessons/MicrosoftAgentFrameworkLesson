// Cache'teki cevaplara 30 saniyelik bir ömür verir.

using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_CachingResponses;

public static class Expiry
{
    private const string ClientKey = "expiring-cache";

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use((innerClient, provider) => new ExpiringCacheChatClient(
                innerClient, provider.GetRequiredService<IDistributedCache>(), lifetime: TimeSpan.FromSeconds(30)));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/expiry", AskAsync);
    }

    private async static Task<ExpiryResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new ExpiryResponse(response.RawRepresentation is null, response.Text);
    }
}

// UseDistributedCache'in ömür için bir ayarı yoktur. Bu sınıf yalnızca cevabın nasıl yazıldığını değiştirir.
public class ExpiringCacheChatClient : DistributedCachingChatClient
{
    private readonly IDistributedCache _cache;
    private readonly DistributedCacheEntryOptions _entryOptions;

    public ExpiringCacheChatClient(IChatClient innerClient, IDistributedCache cache, TimeSpan lifetime)
        : base(innerClient, cache)
    {
        _cache = cache;
        _entryOptions = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = lifetime };
        CacheKeyAdditionalValues = ["expiring"];
    }

    protected override Task WriteCacheAsync(string key, ChatResponse value, CancellationToken cancellationToken)
    {
        byte[] json = JsonSerializer.SerializeToUtf8Bytes(value, JsonSerializerOptions);
        return _cache.SetAsync(key, json, _entryOptions, cancellationToken);
    }
}

public record ExpiryResponse(bool FromCache, string Answer);
