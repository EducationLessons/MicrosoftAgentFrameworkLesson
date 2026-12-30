// Bir işi kaydeder, kuyruğa koyar ve agent'ı beklemeden hemen cevap verir.

using System.Threading.Channels;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public static class StartJob
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-job", StartAsync);
    }

    private async static Task<IResult> StartAsync(int orderNumber, string? complaint, JobsContext database, Channel<QueuedJob> queue, CancellationToken cancellationToken, int failuresToSimulate = 0)
    {
        if (string.IsNullOrWhiteSpace(complaint))
        {
            return Results.Problem("'complaint' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var job = new ComplaintJob
        {
            Id = Guid.NewGuid(),
            OrderNumber = orderNumber,
            Complaint = complaint,
            FailuresToSimulate = failuresToSimulate
        };

        // Önce kaydet: işçi, işi kuyruktan aldığı anda satırı bulmalıdır.
        database.Jobs.Add(job);
        await database.SaveChangesAsync(cancellationToken);

        // Kuyruk doluysa TryWrite beklemez, false döndürür.
        if (!queue.Writer.TryWrite(new QueuedJob(job.Id)))
        {
            database.Jobs.Remove(job);
            await database.SaveChangesAsync(CancellationToken.None);
            return Results.Problem("Kuyruk dolu. Daha sonra tekrar deneyin.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return Results.Accepted($"/3-03/job-state/{job.Id}", new StartedJob(job.Id));
    }
}

public record StartedJob(Guid JobId);
