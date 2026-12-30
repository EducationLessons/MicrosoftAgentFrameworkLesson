// Bütün örneklerin çalıştırdığı workflow: pahalı iadelerde durur ve yöneticiye sorar.

using System.Diagnostics;
using System.Text.Json.Serialization;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

public static class RefundWorkflow
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static ActivitySource Source = new(typeof(RefundWorkflow).Assembly.GetName().Name!);

    public static Workflow Create()
    {
        var checkRefund = new CheckRefundExecutor();
        var decideByRule = new DecideByRuleExecutor();
        var decideByManager = new DecideByManagerExecutor();

        // Dışarıya açılan kapı: RefundCheck dışarı çıkar, ManagerAnswer içeri girer.
        var askManager = RequestPort.Create<RefundCheck, ManagerAnswer>("AskManager");

        return new WorkflowBuilder(checkRefund)
            .AddEdge<RefundCheck>(checkRefund, decideByRule, check => check is { NeedsManager: false })
            .AddEdge<RefundCheck>(checkRefund, askManager, check => check is { NeedsManager: true })
            .AddEdge(askManager, decideByManager)
            .WithOutputFrom(decideByRule, decideByManager)
            .WithName("RefundWorkflow")
            .WithOpenTelemetry(activitySource: Source)
            .Build();
    }

    // Workflow bir soru sorduysa onu, sormadıysa null döndürür.
    public static ExternalRequest? FindQuestion(Run run)
    {
        return run.OutgoingEvents.OfType<RequestInfoEvent>().SingleOrDefault()?.Request;
    }

    // Biten çalıştırmanın kararını döndürür. Hata veren bir adım exception fırlatmaz, yalnızca bir event bırakır.
    public static RefundDecision ReadDecision(Run run)
    {
        if (run.OutgoingEvents.OfType<WorkflowErrorEvent>().FirstOrDefault() is { } error)
        {
            throw new InvalidOperationException("İade workflow'u hata verdi.", error.Exception);
        }

        return run.OutgoingEvents.OfType<WorkflowOutputEvent>().Single().As<RefundDecision>()!;
    }
}

// İki kuralı kontrol eder: teslimattan sonra en fazla 30 gün; 100 avronun üzerinde kararı yönetici verir.
internal sealed class CheckRefundExecutor() : Executor<Order, RefundCheck>("CheckRefund")
{
    public override ValueTask<RefundCheck> HandleAsync(Order message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        bool inTime = message.DaysSinceDelivery <= 30;

        return ValueTask.FromResult(new RefundCheck(message, inTime, NeedsManager: inTime && message.Price > 100));
    }
}

internal sealed class DecideByRuleExecutor() : Executor<RefundCheck, RefundDecision>("DecideByRule")
{
    public override ValueTask<RefundDecision> HandleAsync(RefundCheck message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(message.InTime
            ? new RefundDecision(Approved: true, "Küçük tutar, teslimattan sonraki 30 gün içinde.")
            : new RefundDecision(Approved: false, "Teslimatın üzerinden 30 günden fazla geçmiş."));
    }
}

// Ancak cevap geldikten sonra başlar.
internal sealed class DecideByManagerExecutor() : Executor<ManagerAnswer, RefundDecision>("DecideByManager")
{
    public override ValueTask<RefundDecision> HandleAsync(ManagerAnswer message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(new RefundDecision(message.Approved, message.Reason ?? "Yönetici bir neden yazmadı."));
    }
}

public record RefundCheck(Order Order, bool InTime, bool NeedsManager);

public record ManagerAnswer([property: JsonRequired] bool Approved, string? Reason);

public record RefundDecision(bool Approved, string Reason);
