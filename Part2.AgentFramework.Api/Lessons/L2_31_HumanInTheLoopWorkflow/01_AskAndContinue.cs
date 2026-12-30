// Workflow durur, soru sorar ve cevapla devam eder. Hepsi tek bir istekte görülür.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

public static class AskAndContinue
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-and-continue", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, bool approved, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        // 1. Workflow bitene ya da bir cevap beklemeye başlayana kadar çalışır.
        await using Run run = await InProcessExecution.RunAsync(RefundWorkflow.Create(), order, cancellationToken: cancellationToken);
        RunPart first = await ReadPartAsync(run, cancellationToken);

        if (RefundWorkflow.FindQuestion(run) is not { } question)
        {
            return Results.Ok(new RunParts(first, null, null, RefundWorkflow.ReadDecision(run)));
        }

        // 2. Soru, kişinin ihtiyaç duyduğu verileri taşır.
        question.TryGetDataAs(out RefundCheck? check);

        // 3. Cevap aynı çalıştırmaya geri gönderilir. Burada sorgu parametresinden gelir.
        ExternalResponse answer = question.CreateResponse(new ManagerAnswer(approved, "Cevap sorgu parametresinden geldi."));
        await run.ResumeAsync([answer], cancellationToken);
        RunPart second = await ReadPartAsync(run, cancellationToken);

        return Results.Ok(new RunParts(first, check, second, RefundWorkflow.ReadDecision(run)));
    }

    // NewEvents yalnızca son çağrıdan bu yana gelen event'leri döndürür.
    private async static Task<RunPart> ReadPartAsync(Run run, CancellationToken cancellationToken)
    {
        string[] steps = [.. run.NewEvents.OfType<ExecutorInvokedEvent>().Select(invoked => invoked.ExecutorId)];
        RunStatus status = await run.GetStatusAsync(cancellationToken);

        return new RunPart(steps, status.ToString());
    }
}

public record RunPart(string[] Steps, string Status);

public record RunParts(RunPart BeforeAnswer, RefundCheck? Question, RunPart? AfterAnswer, RefundDecision Decision);
