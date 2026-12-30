// Doğrudan edge: her sonuç her zaman aynı sonraki executor'a gider.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;

public static class DirectEdge
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/direct-edge", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, Refund> calculate = item => new Refund(item.Id, item.Price - 5);
        Func<Refund, string> write = refund => $"{refund.OrderId} numaralı sipariş için {refund.Amount} EUR iade edilecek.";

        ExecutorBinding calculateRefund = calculate.BindAsExecutor("CalculateRefund");
        ExecutorBinding writeLetter = write.BindAsExecutor("WriteLetter");

        // CalculateRefund bir Refund gönderir, WriteLetter bir Refund bekler. Türler uymalıdır.
        Workflow workflow = new WorkflowBuilder(calculateRefund)
            .AddEdge(calculateRefund, writeLetter)
            .WithOutputFrom(writeLetter)
            .WithTelemetry("DirectEdge")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}
