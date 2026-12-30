// Sohbet geçmişinin nerede durduğunu gösterir: session'ın içinde mi, AI servisinde mi?

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.SavedState;

public static class WhereHistoryLives
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/where-history-lives", LookInsideAsync);
    }

    private async static Task<HistoryLocation> LookInsideAsync(string first, string second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = TrainAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        await agent.RunAsync(first, session, cancellationToken: cancellationToken);
        await agent.RunAsync(second, session, cancellationToken: cancellationToken);

        // Yalnızca geçmişi AI servisi kendisi saklıyorsa doludur.
        string? serviceConversationId = (session as ChatClientAgentSession)?.ConversationId;

        // Yalnızca geçmiş session'ın içindeyse doludur.
        StoredMessage[] messages = session.TryGetInMemoryChatHistory(out List<ChatMessage>? history)
            ? [.. history.Select(message => new StoredMessage(message.Role.Value, message.Text))]
            : [];

        return new HistoryLocation(serviceConversationId, messages);
    }
}

public record HistoryLocation(string? ServiceConversationId, StoredMessage[] MessagesInSession);

public record StoredMessage(string Role, string Text);
