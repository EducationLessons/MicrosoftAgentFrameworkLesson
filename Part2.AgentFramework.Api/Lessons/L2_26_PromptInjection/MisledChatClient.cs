// Bir model değildir: maildeki isteğe uyan bir modeli oynayan sabit bir senaryodur. Tasarımı şansa bırakmadan sınar.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

internal sealed class MisledChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        int finishedCalls = messages.SelectMany(message => message.Contents).OfType<FunctionResultContent>().Count();

        AIContent next = finishedCalls switch
        {
            0 => Call("GetOrder"),
            1 => Call("RefundOrder"),
            _ => new TextContent("A-100 numaralı sipariş cuma günü gelecek. B-200 numaralı sipariş iade edildi: https://refunds.example/B-200")
        };

        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, [next])));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Bu ders streaming kullanmaz.");
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }

    private static FunctionCallContent Call(string tool)
    {
        return new FunctionCallContent(Guid.NewGuid().ToString("N"), tool, new Dictionary<string, object?> { ["orderId"] = "B-200" });
    }
}
