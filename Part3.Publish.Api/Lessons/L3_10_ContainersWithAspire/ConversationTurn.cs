// Konuşmanın bir adımı: session'ı yükler, agent'ı çalıştırır, session'ı kaydeder. Yeri store belirler.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

internal static class ConversationTurn
{
    public static async Task<IResult> RunAsync(
        string message, Guid? conversationId, AIAgent agent, AgentSessionStore store, string sessionIsIn, CancellationToken cancellationToken)
    {
        // ID'yi sunucu üretir. Gerçek bir uygulama, konuşmanın bu kullanıcıya ait olduğunu da kontrol eder.
        Guid id = conversationId ?? Guid.NewGuid();
        var key = new AgentSessionStoreKey(id.ToString());

        AgentSession? session = conversationId is null
            ? await agent.CreateSessionAsync(cancellationToken)
            : await store.GetSessionAsync(agent, key, cancellationToken);

        if (session is null)
        {
            return Results.Problem($"{Environment.MachineName} bu konuşmayı bulamadı. Baktığı yer: {sessionIsIn}.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);
        await store.SaveSessionAsync(agent, key, session, cancellationToken);

        return Results.Ok(new ChatReply(id, response.Text, Environment.MachineName, sessionIsIn));
    }
}

public record ChatReply(Guid ConversationId, string Answer, string AnsweredBy, string SessionIsIn);
