// 03 ve 04 numaralı dosyaların çalıştırdığı workflow: iki executor ve aralarında bir edge.

using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Overview;

public static class RefundWorkflow
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static ActivitySource Source = new(typeof(RefundWorkflow).Assembly.GetName().Name!);

    public static Workflow Create()
    {
        var findOrder = new FindOrderExecutor();
        var checkRefund = new CheckRefundExecutor();

        return new WorkflowBuilder(findOrder)
            .AddEdge(findOrder, checkRefund)
            .WithOutputFrom(checkRefund)
            .WithName("RefundWorkflow")
            .WithOpenTelemetry(activitySource: Source)
            .Build();
    }
}

// Bir sipariş numarası alır ve siparişi bir sonraki executor'a gönderir.
internal sealed class FindOrderExecutor() : Executor<int, Order>("FindOrder")
{
    public override ValueTask<Order> HandleAsync(int message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        Order order = Shop.FindOrder(message)
            ?? throw new InvalidOperationException($"{message} numaralı sipariş bulunamadı.");

        return ValueTask.FromResult(order);
    }
}

// Siparişi alır ve kararı döndürür. Bu karar workflow'un çıktısıdır.
internal sealed class CheckRefundExecutor() : Executor<Order, RefundDecision>("CheckRefund")
{
    public override ValueTask<RefundDecision> HandleAsync(Order message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(Shop.CheckRefund(message.DaysSinceDelivery));
    }
}
