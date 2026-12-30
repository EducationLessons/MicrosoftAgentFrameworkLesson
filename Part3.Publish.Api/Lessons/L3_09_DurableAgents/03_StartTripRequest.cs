// Bir gezi talebi başlatır. Talep scheduler'dadır; bu yüzden "202 Accepted" sözü yeniden başlatmadan sonra da geçerlidir.

using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class StartTripRequest
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-trip-request", StartAsync);
    }

    private async static Task<IResult> StartAsync(string? city, DurableTaskClient client, CancellationToken cancellationToken, int approvalSeconds = 3600)
    {
        if (string.IsNullOrWhiteSpace(city) || approvalSeconds is < 1 or > 604_800)
        {
            return Results.Problem("'city' zorunludur, 'approvalSeconds' 1 ile 604800 (yedi gün) arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        string id = await client.ScheduleNewOrchestrationInstanceAsync(
            TripOrchestration.Name, new TripInput(city, approvalSeconds), cancellationToken);

        return Results.Accepted($"/3-09/trip-request/{id}", new StartedTripRequest(id));
    }
}

public record StartedTripRequest(string TripRequestId);
