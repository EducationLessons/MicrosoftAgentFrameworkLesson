// Bir işin ya da son on işin durumunu veritabanından okur.

using Microsoft.EntityFrameworkCore;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public static class JobStates
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/job-state/{jobId:guid}", ReadOneAsync);
        lesson.MapGet("/latest-jobs", ReadLatestAsync);
    }

    private async static Task<IResult> ReadOneAsync(Guid jobId, JobsContext database, CancellationToken cancellationToken)
    {
        ComplaintJob? job = await database.Jobs.FindAsync([jobId], cancellationToken);

        return job is null
            ? Results.Problem("Böyle bir iş yok.", statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(new JobReport(job.OrderNumber, job.State, job.Attempts, job.StartedAtUtc, job.FinishedAtUtc, job.Result));
    }

    private static Task<JobReport[]> ReadLatestAsync(JobsContext database, CancellationToken cancellationToken)
    {
        return database.Jobs
            .OrderByDescending(job => job.CreatedAtUtc)
            .Take(10)
            .Select(job => new JobReport(job.OrderNumber, job.State, job.Attempts, job.StartedAtUtc, job.FinishedAtUtc, job.Result))
            .ToArrayAsync(cancellationToken);
    }
}

public record JobReport(int OrderNumber, string State, int Attempts, DateTime? StartedAtUtc, DateTime? FinishedAtUtc, string? Result);
