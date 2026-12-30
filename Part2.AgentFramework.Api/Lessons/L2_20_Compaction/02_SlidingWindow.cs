// Yalnızca son üç turu gönderir; eski turlar saklanır ama model onları görmez.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Compaction;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

// Compaction deneyseldir; bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

public static class SlidingWindow
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/sliding-window", RunAsync);
    }

    private async static Task<ConversationResult> RunAsync(string lastQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Üçten fazla tur olunca en eskileri çıkarır. Bir tur, kullanıcı mesajı ve ondan sonraki her şeydir.
        var strategy = new SlidingWindowCompactionStrategy(CompactionTriggers.TurnsExceed(3));

        var recorder = new RecordingChatClient(chatClient);

        // Provider, agent ile model arasında durur ve her model çağrısından önce listeyi kısaltır.
        AIAgent agent = recorder
            .AsBuilder()
            .UseAIContextProviders(new CompactionProvider(strategy))
            .BuildAIAgent(TripConversation.Instructions, name: "TripPlanner")
            .WithTelemetry();

        return await TripConversation.RunAsync(agent, recorder, lastQuestion, cancellationToken);
    }
}
