// Tek bir işi yapar: agent'ı çalıştırır, hata olursa en fazla üç kez dener ve sonucu kaydeder.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public partial class ComplaintHandler(JobsContext database, IChatClient chatClient, ILogger<ComplaintHandler> logger)
{
    private const int MaxAttempts = 3;

    public async Task HandleAsync(Guid jobId, CancellationToken cancellationToken)
    {
        ComplaintJob job = await database.Jobs.FindAsync([jobId], cancellationToken)
            ?? throw new InvalidOperationException("İş veritabanında yok.");
        job.State = JobState.Running;
        job.StartedAtUtc = DateTime.UtcNow;

        while (job.State == JobState.Running)
        {
            job.Attempts++;
            await database.SaveChangesAsync(cancellationToken);

            try
            {
                if (job.Attempts <= job.FailuresToSimulate)
                {
                    throw new HttpRequestException("Taklit hata: model sağlayıcısına ulaşılamadı.");
                }

                AIAgent agent = ComplaintAgent.Create(chatClient, job.OrderNumber);
                AgentResponse response = await agent.RunAsync(job.Complaint, cancellationToken: cancellationToken);
                job.Result = response.Text;
                job.State = JobState.Done;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                LogFailedAttempt(exception, jobId, job.Attempts);

                if (job.Attempts == MaxAttempts)
                {
                    job.State = JobState.Failed;
                }
                else
                {
                    // 2 saniye, sonra 4 saniye bekle.
                    await Task.Delay(TimeSpan.FromSeconds(2 * job.Attempts), cancellationToken);
                }
            }
        }

        job.FinishedAtUtc = DateTime.UtcNow;
        await database.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(LogLevel.Warning, "{JobId} numaralı iş, {Attempt}. deneme başarısız")]
    private partial void LogFailedAttempt(Exception exception, Guid jobId, int attempt);
}
