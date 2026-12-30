// Kendi failover kuralımız: hata veren modeli bir süre dinlendirir, sonraki istekler onu hiç denemez.

using System.Collections.Concurrent;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_25_RoutingAndFailover.Failover;

public sealed partial class CooldownFailoverChatClient : FailoverChatClient
{
    private readonly IReadOnlyList<IChatClient> _clients;
    private readonly TimeSpan _cooldown;
    private readonly ILogger<CooldownFailoverChatClient> _logger;
    private readonly ConcurrentDictionary<IChatClient, DateTimeOffset> _restingUntil = new();

    public CooldownFailoverChatClient(IReadOnlyList<IChatClient> clients, TimeSpan cooldown, ILogger<CooldownFailoverChatClient> logger)
    {
        _clients = clients;
        _cooldown = cooldown;
        _logger = logger;

        // Sınır yoksa base class, SelectClientAsync bir istemci verdiği sürece denemeye devam eder.
        MaximumAttemptsPerRequest = clients.Count;
    }

    public string?[] RestingModels => [.. _clients.Where(IsResting).Select(ModelOf)];

    // Her denemeden önce çağrılır: dinlenmeyen ilk modeli seçer.
    protected override ValueTask<IChatClient> SelectClientAsync(RoutingContext context, CancellationToken cancellationToken)
    {
        IChatClient client = _clients.FirstOrDefault(client => !IsResting(client))
            ?? throw new InvalidOperationException("Bütün modeller dinleniyor.");

        return ValueTask.FromResult(client);
    }

    // Her denemeden sonra çağrılır: başarılı da olsa, başarısız da olsa.
    protected override ValueTask OnRoutingUpdateAsync(RoutingContext context, FailoverChatClientAttempt attempt, bool isTerminal, CancellationToken cancellationToken)
    {
        // İptal edilen istek modelin hatası değildir.
        if (attempt.Exception is not null and not OperationCanceledException)
        {
            _restingUntil[attempt.Client] = DateTimeOffset.UtcNow + _cooldown;
            LogResting(ModelOf(attempt.Client), attempt.Duration.TotalMilliseconds, _cooldown.TotalSeconds, attempt.Exception.Message);
        }

        return ValueTask.CompletedTask;
    }

    private bool IsResting(IChatClient client)
    {
        return _restingUntil.TryGetValue(client, out DateTimeOffset until) && until > DateTimeOffset.UtcNow;
    }

    private static string? ModelOf(IChatClient client)
    {
        return client.GetService<ChatClientMetadata>()?.DefaultModelId;
    }

    [LoggerMessage(LogLevel.Warning, "{Model} {Milliseconds:F0} ms sonra hata verdi ve {Seconds} saniye dinlenecek: {Error}")]
    private partial void LogResting(string? model, double milliseconds, double seconds, string error);
}
