// Dakikada bir çalışır: yeni biten şikâyetler varsa agent bunlardan tek bir özet yazar.

using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public partial class SummaryWorker(IServiceScopeFactory scopes, IChatClient chatClient, ILogger<SummaryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(name: "SummaryAgent", instructions: "Şikâyet notlarını destek ekibi için tek bir kısa cümlede özetle.")
            .WithTelemetry();
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await SummarizeAsync(agent, stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                LogSummaryError(exception);
            }
        }
    }

    private async Task SummarizeAsync(AIAgent agent, CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopes.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<JobsContext>();
        List<ComplaintJob> jobs = await database.Jobs
            .Where(job => job.State == JobState.Done && !job.Summarized)
            .ToListAsync(cancellationToken);

        // Yeni bir şey yoksa model çağrılmaz ve token harcanmaz.
        if (jobs.Count == 0)
        {
            return;
        }

        AgentResponse response = await agent.RunAsync(string.Join('\n', jobs.Select(job => job.Result)), cancellationToken: cancellationToken);

        jobs.ForEach(job => job.Summarized = true);
        database.Summaries.Add(new ComplaintSummary { CreatedAtUtc = DateTime.UtcNow, Complaints = jobs.Count, Text = response.Text });
        await database.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(LogLevel.Error, "Özet yazılamadı. Bir dakika sonra tekrar denenecek")]
    private partial void LogSummaryError(Exception exception);
}
