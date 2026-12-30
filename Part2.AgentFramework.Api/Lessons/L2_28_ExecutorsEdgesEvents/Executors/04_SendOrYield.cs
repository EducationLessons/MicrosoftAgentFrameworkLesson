// İki yol: SendMessageAsync sonraki executor'a, YieldOutputAsync workflow'u çağırana gider.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Executors;

public static class SendOrYield
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/send-or-yield", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var approveRefund = new ApproveRefund(returnFee: 5);
        var payRefund = new PayRefund(currency: "EUR");

        // Yalnızca WithOutputFrom'daki executor'ların çıktısı çağırana ulaşır.
        Workflow workflow = new WorkflowBuilder(approveRefund)
            .AddEdge(approveRefund, payRefund)
            .WithOutputFrom(approveRefund, payRefund)
            .WithTelemetry("SendOrYield")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}

internal sealed partial class ApproveRefund(decimal returnFee) : Executor("ApproveRefund")
{
    // Metot bir şey döndürmez, bu yüzden göndereceği ve üreteceği türleri burada bildirir.
    [MessageHandler(Send = [typeof(Refund)], Yield = [typeof(string)])]
    private async ValueTask HandleAsync(Order order, IWorkflowContext context, CancellationToken cancellationToken)
    {
        await context.YieldOutputAsync($"{order.Product} için iade onaylandı.", cancellationToken);
        await context.SendMessageAsync(new Refund(order.Id, order.Price - returnFee), cancellationToken);
    }
}

internal sealed partial class PayRefund(string currency) : Executor("PayRefund")
{
    [MessageHandler(Yield = [typeof(string)])]
    private async ValueTask HandleAsync(Refund refund, IWorkflowContext context, CancellationToken cancellationToken)
    {
        await context.YieldOutputAsync($"{refund.Amount} {currency} ödendi.", cancellationToken);
    }
}
