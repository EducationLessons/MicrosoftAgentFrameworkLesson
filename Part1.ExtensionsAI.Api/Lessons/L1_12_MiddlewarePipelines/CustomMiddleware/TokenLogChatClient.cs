// DelegatingChatClient'tan türeyen kendi middleware sınıfımızı tanımlar.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.CustomMiddleware;

// Her çağrının token kullanımını log'a yazar.
public partial class TokenLogChatClient(IChatClient innerClient, ILogger<TokenLogChatClient> logger) : DelegatingChatClient(innerClient)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        
        
        ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);

        LogUsage("Normal", response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
        return response;
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var updates = new List<ChatResponseUpdate>();

        // Her güncellemeyi hemen ilet. Kullanım bilgisi sonda geldiği için bir kopyasını sakla.
        await foreach (ChatResponseUpdate update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            updates.Add(update);
            yield return update;
        }

        UsageDetails? usage = updates.ToChatResponse().Usage;
        LogUsage("Akış", usage?.InputTokenCount, usage?.OutputTokenCount);
    }

    [LoggerMessage(LogLevel.Information, "{Kind} çağrısı {InputTokens} girdi ve {OutputTokens} çıktı token'ı kullandı")]
    private partial void LogUsage(string kind, long? inputTokens, long? outputTokens);
}
