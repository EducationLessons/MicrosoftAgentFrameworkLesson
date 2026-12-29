// RunAsync ile RunStreamingAsync'i, ilk metnin ve cevabın tamamının ne kadar sürede geldiğine göre karşılaştırır.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class TwoWaysToRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/two-ways-to-run", MeasureBothAsync);
    }

    private async static Task<TwoWaysToRunResponse> MeasureBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Kullanıcının görevi için numaralı adımlardan oluşan ayrıntılı bir plan yaz. Her adımı tam bir paragrafla açıkla.")
            .WithTelemetry();

        // Tek await: cevabın tamamı hazır olana kadar hiçbir şey gelmez.
        var watch = Stopwatch.StartNew();
        await agent.RunAsync(task, cancellationToken: cancellationToken);
        double runSeconds = watch.Elapsed.TotalSeconds;

        // Aynı agent, aynı görev: döngü gövdesi, model hâlâ yazarken her parça için çalışır.
        watch.Restart();
        double? firstTextSeconds = null;

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: cancellationToken))
        {
            if (update.Text.Length > 0)
            {
                firstTextSeconds ??= watch.Elapsed.TotalSeconds;
            }
        }

        return new TwoWaysToRunResponse(runSeconds, firstTextSeconds, watch.Elapsed.TotalSeconds);
    }
}

public record TwoWaysToRunResponse(double RunAnswerSeconds, double? StreamFirstTextSeconds, double StreamEndSeconds);
