// Streaming fonksiyonu verilmezse cevabın artık parça parça gelmediğini gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.AgentLayer;

public static class KeepStreaming
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/keep-streaming", CompareAsync);
    }

    private async static Task<StreamingComparison> CompareAsync(string question, RunTimer timer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Yanlış: streaming çağrıları da MeasureAsync'ten geçer ve cevabın tamamını bekler.
        AIAgent runFuncOnly = CinemaAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: timer.MeasureAsync, runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        // Doğru: her çağrı türünün kendi fonksiyonu var.
        AIAgent bothFuncs = CinemaAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: timer.MeasureAsync, runStreamingFunc: timer.MeasureStreamingAsync)
            .Build()
            .WithTelemetry();

        return new StreamingComparison(
            await CountTextUpdatesAsync(runFuncOnly, question, cancellationToken),
            await CountTextUpdatesAsync(bothFuncs, question, cancellationToken));
    }

    // Kullanıcının cevabı kaç parça halinde göreceğini sayar.
    private async static Task<int> CountTextUpdatesAsync(AIAgent agent, string question, CancellationToken cancellationToken)
    {
        return await agent.RunStreamingAsync(question, cancellationToken: cancellationToken)
            .CountAsync(update => update.Text.Length > 0, cancellationToken);
    }
}

public record StreamingComparison(int TextUpdatesWithRunFuncOnly, int TextUpdatesWithBothFuncs);
