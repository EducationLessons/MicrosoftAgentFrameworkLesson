// Modelin yerine geçer: hazır cevapları sırayla verir ve agent'ın gönderdiklerini saklar.

using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public sealed class ScriptedChatClient(params ChatMessage[] script) : IChatClient
{
    private readonly Queue<ChatMessage> _script = new(script);

    public List<ScriptedRequest> Requests { get; } = [];

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Requests.Add(new ScriptedRequest([.. messages], options));

        return Task.FromResult(new ChatResponse(_script.Dequeue()));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Senaryoda streaming cevap yok.");
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return null;
    }

    public void Dispose()
    {
    }
}

public record ScriptedRequest(ChatMessage[] Messages, ChatOptions? Options);
