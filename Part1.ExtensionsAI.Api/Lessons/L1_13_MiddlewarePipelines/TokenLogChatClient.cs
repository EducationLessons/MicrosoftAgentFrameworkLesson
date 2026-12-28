using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

// Writes the token usage of every call to the log.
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

        // Pass every update on at once. Keep a copy, because the usage comes at the end.
        await foreach (ChatResponseUpdate update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            updates.Add(update);
            yield return update;
        }

        UsageDetails? usage = updates.ToChatResponse().Usage;
        LogUsage("Streaming", usage?.InputTokenCount, usage?.OutputTokenCount);
    }

    [LoggerMessage(LogLevel.Information, "{Kind} call used {InputTokens} input and {OutputTokens} output tokens")]
    private partial void LogUsage(string kind, long? inputTokens, long? outputTokens);
}
