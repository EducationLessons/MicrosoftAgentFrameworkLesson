// Model çağrılarını ve token'ları sayar; dersin bütün örnekleri bunu kullanır.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

// Modelden hemen önce durur, bu yüzden tool döngüsünün içindeki çağrılar dahil her çağrıyı sayar.
internal sealed class CountingChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    private int _calls;
    private long _inputTokens;
    private long _outputTokens;

    public Cost Cost => new(_calls, _inputTokens, _outputTokens);

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);

        _calls++;
        _inputTokens += response.Usage?.InputTokenCount ?? 0;
        _outputTokens += response.Usage?.OutputTokenCount ?? 0;

        return response;
    }
}

public record Cost(int ModelCalls, long InputTokens, long OutputTokens);
