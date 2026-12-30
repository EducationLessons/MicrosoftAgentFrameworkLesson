// Süresi dolan iadeleri kapatır: kimse cevap vermediyse workflow "hayır" cevabıyla devam eder.

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

internal sealed class CloseLateRefunds : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            foreach (WaitingRefund refund in WaitingRefunds.FindLate())
            {
                // Workflow için "kimse cevap vermedi" de diğerleri gibi bir cevaptır.
                await refund.TryAnswerAsync(new ManagerAnswer(Approved: false, "Hiçbir yönetici zamanında cevap vermedi."));
            }
        }
    }
}
