// Uygulama çalıştığı sürece kuyruktan iş alır: aynı anda en fazla iki iş, her iş için yeni bir scope ve temiz bir kapanış.

using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public sealed partial class JobWorker(Channel<QueuedJob> queue, IServiceScopeFactory scopes, ILogger<JobWorker> logger) : BackgroundService
{
    private const int MaxParallelJobs = 2;

    // Host'un 30 saniyelik kapanış süresinden kısa olmalıdır.
    private readonly static TimeSpan TimeToFinish = TimeSpan.FromSeconds(20);

    private readonly CancellationTokenSource _runningJobs = new();

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopes.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<JobsContext>();
        await database.Database.EnsureCreatedAsync(cancellationToken);

        // Kuyruk şu anda boştur. Önceki process'ten yarım kalan işleri artık kimse yapmayacak.
        await database.Jobs
            .Where(job => job.State == JobState.Waiting || job.State == JobState.Running)
            .ExecuteUpdateAsync(update => update.SetProperty(job => job.State, JobState.Lost), cancellationToken);

        await base.StartAsync(cancellationToken);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.WhenAll(Enumerable.Range(0, MaxParallelJobs).Select(_ => TakeJobsAsync(stoppingToken)));
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        // Kapanış başlayınca çalışan işler hemen iptal edilmez, bitmeleri için biraz süre alır.
        _runningJobs.CancelAfter(TimeToFinish);

        return base.StopAsync(cancellationToken);
    }

    private async Task TakeJobsAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Kapanış başlayınca exception fırlatır ve döngüyü bitirir. Kuyrukta bekleyen işler alınmaz.
            QueuedJob job = await queue.Reader.ReadAsync(stoppingToken);

            try
            {
                // Bu sınıf singleton'dır, JobsContext ise scoped. Bu yüzden her iş kendi scope'unu alır.
                await using AsyncServiceScope scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ComplaintHandler>().HandleAsync(job.JobId, _runningJobs.Token);
            }
            catch (Exception exception)
            {
                // Buradan kaçan bir exception yalnızca bu işi değil, bütün uygulamayı durdururdu.
                LogJobError(exception, job.JobId);
            }
        }
    }

    public override void Dispose()
    {
        _runningJobs.Dispose();
        base.Dispose();
    }

    [LoggerMessage(LogLevel.Error, "{JobId} numaralı iş yarım kaldı")]
    private partial void LogJobError(Exception exception, Guid jobId);
}
