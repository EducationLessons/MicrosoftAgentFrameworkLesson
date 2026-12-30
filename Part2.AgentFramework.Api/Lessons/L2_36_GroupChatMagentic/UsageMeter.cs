// Bir isteğin model çağrılarını ve token'larını sayar.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

// Yalnızca streaming olmayan çağrıları sayar.
// Dispose etmeyin: içteki client da dispose edilir, onu ise bütün uygulama paylaşır.
internal sealed class UsageMeter(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public Usage Total { get; private set; } = new(0, 0, 0);

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        ChatResponse response = await base.GetResponseAsync(messages, options, cancellationToken);

        Total = new Usage(
            Total.ModelCalls + 1,
            Total.InputTokens + (response.Usage?.InputTokenCount ?? 0),
            Total.OutputTokens + (response.Usage?.OutputTokenCount ?? 0));

        return response;
    }
}

public record Usage(int ModelCalls, long InputTokens, long OutputTokens);
