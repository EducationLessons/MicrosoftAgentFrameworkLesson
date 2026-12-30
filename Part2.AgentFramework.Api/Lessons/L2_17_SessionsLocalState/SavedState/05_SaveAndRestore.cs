// Bir session'ı JSON'a çevirir, geri yükler ve konuşmaya devam eder.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.SavedState;

public static class SaveAndRestore
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/save-and-restore", RunAsync);
    }

    private async static Task<RestoredConversation> RunAsync(string first, string second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = TrainAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        await agent.RunAsync(first, session, cancellationToken: cancellationToken);

        // Agent kendi session'ını JSON'a, sonra da yeni bir session nesnesine çevirir.
        JsonElement saved = await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken);
        AgentSession restored = await agent.DeserializeSessionAsync(saved, cancellationToken: cancellationToken);

        AgentResponse response = await agent.RunAsync(second, restored, cancellationToken: cancellationToken);

        // Yalnızca inceleyebilmeniz için döndürülür. Gerçek bir API bu JSON'u sunucuda tutar.
        return new RestoredConversation(response.Text, saved);
    }
}

public record RestoredConversation(string Answer, JsonElement SavedSession);
