// Gezi talebini scheduler'dan okur. Yeniden başlatmadan önce ve sonra çağırın, iki sayacı karşılaştırın.

using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class TripRequestState
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/trip-request/{id}", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(string id, DurableTaskClient client, CancellationToken cancellationToken)
    {
        OrchestrationMetadata? request = await client.GetInstanceAsync(id, getInputsAndOutputs: true, cancellationToken);

        if (request is null)
        {
            return Results.Problem("Scheduler böyle bir gezi talebi bilmiyor.", statusCode: StatusCodes.Status404NotFound);
        }

        return Results.Ok(new TripReport(
            request.RuntimeStatus.ToString(),
            request.IsCompleted ? null : request.ReadCustomStatusAs<TripProgress>(),
            request.RuntimeStatus == OrchestrationRuntimeStatus.Completed ? request.ReadOutputAs<TripResult>() : null,
            Environment.ProcessId,
            TripAgent.ModelCallsInThisProcess));
    }
}

public record TripReport(string Status, TripProgress? Progress, TripResult? Result, int ProcessId, int ModelCallsInThisProcess);
