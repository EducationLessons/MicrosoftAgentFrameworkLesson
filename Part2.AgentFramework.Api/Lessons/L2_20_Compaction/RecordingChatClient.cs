// Modele gerçekten hangi mesajların gittiğini kaydeder; dersin üç örneği de bunu kullanır.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

// Modelden hemen önce durur, bu yüzden compaction'dan sonra kalan listeyi görür.
internal sealed class RecordingChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public IReadOnlyList<ChatMessage> LastSentMessages { get; private set; } = [];

    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        LastSentMessages = [.. messages];

        return base.GetResponseAsync(LastSentMessages, options, cancellationToken);
    }
}
