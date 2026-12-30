// Session'ları deneysel InMemoryAgentSessionStore ile saklar ve kullanıcıları birbirinden ayırır.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatasıyla build'i durdurur.
// Onu yalnızca bu dosya kullanır ve MAAI001'i yalnızca bu dosya kapatır.
#pragma warning disable MAAI001

using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.SavedState;

public static class UseSessionStore
{
    // Bütün uygulama için tek bir store. JSON'u bellekte tutar, bu yüzden yeniden başlatınca silinir.
    private readonly static InMemoryAgentSessionStore Store = new();

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/use-session-store", ChatAsync);
    }

    // X-User header'ı gerçek bir girişin yerini tutar. Kendi uygulamanızda kullanıcıyı kimliği doğrulanmış istekten alın.
    private async static Task<StoreReply> ChatAsync(
        string conversationId, string message, [FromHeader(Name = "X-User")] string user, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = TrainAgent.Create(chatClient);

        // Kullanıcı anahtarın parçasıdır, bu yüzden kimse başka bir kullanıcının konuşmasını açamaz.
        AgentSessionStoreKey key = new AgentSessionStoreKey(conversationId).WithPartition("userId", user);

        AgentSession session = await Store.GetOrCreateSessionAsync(agent, key, cancellationToken);
        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        // Store kendiliğinden kaydetmez.
        await Store.SaveSessionAsync(agent, key, session, cancellationToken);

        return new StoreReply(user, conversationId, response.Text);
    }
}

public record StoreReply(string User, string ConversationId, string Answer);
