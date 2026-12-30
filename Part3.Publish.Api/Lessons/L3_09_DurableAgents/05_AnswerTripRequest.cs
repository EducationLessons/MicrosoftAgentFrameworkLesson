// Yöneticinin cevabı. Bekleyen gezi talebine external event olarak ulaşır.

using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class AnswerTripRequest
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/trip-request/{id}/answer", AnswerAsync);
    }

    private async static Task<IResult> AnswerAsync(string id, bool approved, DurableTaskClient client, CancellationToken cancellationToken)
    {
        OrchestrationMetadata? request = await client.GetInstanceAsync(id, cancellationToken);

        if (request is null)
        {
            return Results.Problem("Scheduler böyle bir gezi talebi bilmiyor.", statusCode: StatusCodes.Status404NotFound);
        }

        if (request.IsCompleted)
        {
            return Results.Problem("Bu gezi talebi zaten kapandı.", statusCode: StatusCodes.Status409Conflict);
        }

        await client.RaiseEventAsync(id, TripOrchestration.ApprovalEvent, approved, cancellationToken);

        return Results.Accepted($"/3-09/trip-request/{id}");
    }
}
