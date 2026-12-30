// Background response destekleyen bir sağlayıcının yerine geçen taklit client. Model çağırmaz: her zaman aynı cevabı döndürür.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

internal sealed class ScriptedBackgroundChatClient : IChatClient
{
    private const string Answer =
        "PostgreSQL de SQL Server da küçük bir mağaza için iyi seçimlerdir. PostgreSQL ücretsizdir ve neredeyse her yerde çalışır. " +
        "SQL Server'ın araçları güçlüdür ve diğer Microsoft ürünleriyle iyi uyuşur. " +
        "Ekibinizin zaten bildiği veritabanıyla başlayın ve yedeklerinizi test edin.";

    private readonly static string[] Words = Answer.Split(' ');
    private readonly static TimeSpan TimePerWord = TimeSpan.FromMilliseconds(250);

    // Sağlayıcı her cevabın ne zaman başladığını hatırlar. Kaç kelimenin hazır olduğunu saat belirler.
    private readonly ConcurrentDictionary<string, DateTimeOffset> _startTimes = new();

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Position position = StartOrContinue(options);
        TimeSpan timeLeft = TimeUntilReady(position.ResponseId, Words.Length);

        // Hazır değil: cevap yerine bir token ile hemen dön.
        if (timeLeft > TimeSpan.Zero && AllowsBackground(options))
        {
            return new ChatResponse { ResponseId = position.ResponseId, ContinuationToken = ToToken(position) };
        }

        await Task.Delay(timeLeft > TimeSpan.Zero ? timeLeft : TimeSpan.Zero, cancellationToken);

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, Answer))
        {
            ResponseId = position.ResponseId,
            FinishReason = ChatFinishReason.Stop
        };
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        Position position = StartOrContinue(options);

        for (int index = position.NextWord; index < Words.Length; index++)
        {
            TimeSpan timeLeft = TimeUntilReady(position.ResponseId, index + 1);
            await Task.Delay(timeLeft > TimeSpan.Zero ? timeLeft : TimeSpan.Zero, cancellationToken);

            yield return new ChatResponseUpdate(ChatRole.Assistant, index == 0 ? Words[index] : $" {Words[index]}")
            {
                ResponseId = position.ResponseId,
                MessageId = position.ResponseId,
                // Her token bu kelimeden sonraki kelimeyi gösterir.
                ContinuationToken = AllowsBackground(options) ? ToToken(position with { NextWord = index + 1 }) : null
            };
        }

        // Son update cevabın tamamlandığını söyler. Token'ı yoktur.
        yield return new ChatResponseUpdate
        {
            ResponseId = position.ResponseId,
            MessageId = position.ResponseId,
            FinishReason = ChatFinishReason.Stop
        };
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;
    }

    public void Dispose()
    {
        // Serbest bırakılacak bir şey yok.
    }

    private static bool AllowsBackground(ChatOptions? options)
    {
        return options?.AllowBackgroundResponses is true || options?.ContinuationToken is not null;
    }

    private static ResponseContinuationToken ToToken(Position position)
    {
        return ResponseContinuationToken.FromBytes(JsonSerializer.SerializeToUtf8Bytes(position));
    }

    private Position StartOrContinue(ChatOptions? options)
    {
        if (options?.ContinuationToken is { } token)
        {
            return JsonSerializer.Deserialize<Position>(token.ToBytes().Span)
                ?? throw new InvalidOperationException("Continuation token boş.");
        }

        var position = new Position($"resp_{Guid.NewGuid():N}", NextWord: 0);
        _startTimes[position.ResponseId] = DateTimeOffset.UtcNow;

        return position;
    }

    private TimeSpan TimeUntilReady(string responseId, int wordCount)
    {
        return _startTimes.TryGetValue(responseId, out DateTimeOffset startedAt)
            ? startedAt + (TimePerWord * wordCount) - DateTimeOffset.UtcNow
            : throw new InvalidOperationException($"Sağlayıcı '{responseId}' cevabını tanımıyor.");
    }

    private sealed record Position(string ResponseId, int NextWord);
}
