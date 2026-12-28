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

    private static async Task<TwoWaysToRunResponse> MeasureBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Write a detailed plan with numbered steps for the user's task. Explain each step in a full paragraph.")
            .WithTelemetry();

        // One await: nothing arrives until the whole answer is ready.
        var watch = Stopwatch.StartNew();
        await agent.RunAsync(task, cancellationToken: cancellationToken);
        double runSeconds = watch.Elapsed.TotalSeconds;

        // Same agent, same task: the loop body runs for each piece while the model is still writing.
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
