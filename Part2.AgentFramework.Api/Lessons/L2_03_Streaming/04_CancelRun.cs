using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class CancelRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cancel-run", RunAndCancelAsync);
    }

    private static async Task<CancelRunResponse> RunAndCancelAsync(
        string task, double seconds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Write a detailed plan with numbered steps for the user's task. Explain each step in a full paragraph.")
            .WithTelemetry();

        // Cancelled by the timer, or by the caller when it disconnects.
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stop.CancelAfter(TimeSpan.FromSeconds(seconds));

        List<AgentResponseUpdate> updates = [];
        bool cancelled = false;

        try
        {
            await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: stop.Token))
            {
                updates.Add(update);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            cancelled = true;
        }

        // The updates that arrived before the stop still make an AgentResponse, but only a partial one.
        AgentResponse partial = updates.ToAgentResponse();

        return new CancelRunResponse(cancelled, partial.Text, partial.Usage?.OutputTokenCount);
    }
}

public record CancelRunResponse(bool Cancelled, string Answer, long? OutputTokens);
