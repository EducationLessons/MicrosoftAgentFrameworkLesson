// Karar bekleyen workflow çalıştırmalarını iki HTTP isteği arasında saklar.

using System.Collections.Concurrent;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

// İadeleri bu process'in belleğinde tutar. Yeniden başlatınca silinirler.
internal static class WaitingRefunds
{
    private readonly static ConcurrentDictionary<string, WaitingRefund> Refunds = new();

    public static WaitingRefund Add(Run run, ExternalRequest question, TimeSpan timeToAnswer)
    {
        var refund = new WaitingRefund(run, question, DateTimeOffset.UtcNow + timeToAnswer);
        Refunds[refund.Id] = refund;

        return refund;
    }

    public static WaitingRefund? Find(string refundId)
    {
        return Refunds.GetValueOrDefault(refundId);
    }

    public static IEnumerable<WaitingRefund> FindLate()
    {
        return Refunds.Values.Where(refund => refund.IsOpen && refund.AnswerUntil <= DateTimeOffset.UtcNow);
    }
}

internal sealed class WaitingRefund(Run run, ExternalRequest question, DateTimeOffset answerUntil)
{
    private bool _answered;

    // Workflow her soruya benzersiz bir ID verir.
    public string Id => question.RequestId;

    public DateTimeOffset AnswerUntil => answerUntil;

    public bool IsOpen => !Volatile.Read(ref _answered);

    public RefundDecision? Decision { get; private set; }

    // İki cevap aynı anda gelse bile yalnızca ilkini alır ve çalıştırmayı devam ettirir.
    public async Task<bool> TryAnswerAsync(ManagerAnswer answer)
    {
        if (Interlocked.Exchange(ref _answered, true))
        {
            return false;
        }

        await using (run)
        {
            await run.ResumeAsync([question.CreateResponse(answer)]);
            Decision = RefundWorkflow.ReadDecision(run);
        }

        return true;
    }
}
