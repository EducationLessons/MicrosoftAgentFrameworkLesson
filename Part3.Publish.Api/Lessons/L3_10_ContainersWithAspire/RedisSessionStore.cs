// Her session'ı Redis'te tek bir JSON metni olarak tutar. API'nin bütün kopyaları aynı yeri okur ve yazar.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using System.Text.Json;
using Microsoft.Agents.AI;
using StackExchange.Redis;

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

internal sealed class RedisSessionStore(IConnectionMultiplexer redis) : AgentSessionStore
{
    // Bir gün boyunca sürdürülmeyen konuşma silinir.
    private readonly static TimeSpan Lifetime = TimeSpan.FromDays(1);

    public override async ValueTask SaveSessionAsync(AIAgent agent, AgentSessionStoreKey key, AgentSession session, CancellationToken cancellationToken = default)
    {
        JsonElement json = await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken);
        await redis.GetDatabase().StringSetAsync(GetRedisKey(key), json.GetRawText(), Lifetime);
    }

    public override async ValueTask<AgentSession?> GetSessionAsync(AIAgent agent, AgentSessionStoreKey key, CancellationToken cancellationToken = default)
    {
        string? json = await redis.GetDatabase().StringGetAsync(GetRedisKey(key));

        return json is null
            ? null
            : await agent.DeserializeSessionAsync(JsonElement.Parse(json), cancellationToken: cancellationToken);
    }

    public override async ValueTask DeleteSessionAsync(AIAgent agent, AgentSessionStoreKey key, CancellationToken cancellationToken = default)
    {
        await redis.GetDatabase().KeyDeleteAsync(GetRedisKey(key));
    }

    // Partition'lar farklı agent'ların ve kullanıcıların session'larını ayırır, bu yüzden anahtarın parçası olmalıdır.
    private static string GetRedisKey(AgentSessionStoreKey key)
    {
        IEnumerable<string> partitions = (key.Partitions ?? new Dictionary<string, string>())
            .OrderBy(partition => partition.Key, StringComparer.Ordinal)
            .Select(partition => $"{partition.Key}={partition.Value}");

        return string.Join(':', ["session", .. partitions, key.SessionId]);
    }
}
