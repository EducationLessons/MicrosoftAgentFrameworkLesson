// İşlerin ve özetlerin tabloları. Kuyrukta yalnızca işin ID'si durur, geri kalan her şey buradadır.

using Microsoft.EntityFrameworkCore;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public class JobsContext(DbContextOptions<JobsContext> options) : DbContext(options)
{
    public DbSet<ComplaintJob> Jobs => Set<ComplaintJob>();

    public DbSet<ComplaintSummary> Summaries => Set<ComplaintSummary>();
}

public record QueuedJob(Guid JobId);

public class ComplaintJob
{
    public Guid Id { get; init; }
    public required int OrderNumber { get; init; }
    public required string Complaint { get; init; }
    public int FailuresToSimulate { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public string State { get; set; } = JobState.Waiting;
    public int Attempts { get; set; }
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
    public string? Result { get; set; }
    public bool Summarized { get; set; }
}

public class ComplaintSummary
{
    public int Id { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required int Complaints { get; init; }
    public required string Text { get; init; }
}

public static class JobState
{
    public const string Waiting = "waiting";
    public const string Running = "running";
    public const string Done = "done";
    public const string Failed = "failed";
    public const string Lost = "lost";
}
