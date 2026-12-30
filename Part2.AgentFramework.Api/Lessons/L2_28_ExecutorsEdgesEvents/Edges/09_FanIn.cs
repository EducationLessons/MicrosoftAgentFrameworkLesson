// Fan-in: hedef executor, bütün kaynaklardan mesaj gelene kadar bekler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;

public static class FanIn
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/fan-in", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, Order> register = item => item;
        Func<Order, Refund> product = item => new Refund(item.Id, item.Price);
        Func<Order, Refund> shipping = item => new Refund(item.Id, item.Price >= 200 ? 40 : 5);

        ExecutorBinding registerReturn = register.BindAsExecutor("RegisterReturn");
        ExecutorBinding productPrice = product.BindAsExecutor("ProductPrice");
        ExecutorBinding shippingCost = shipping.BindAsExecutor("ShippingCost");
        var addUp = new AddUp(expectedParts: 2);

        // Seçici olmadan fan-out bütün hedeflere gider. Sonra iki sonuç AddUp'ta birleşir.
        Workflow workflow = new WorkflowBuilder(registerReturn)
            .AddFanOutEdge(registerReturn, targets: [productPrice, shippingCost])
            .AddFanInBarrierEdge([productPrice, shippingCost], addUp)
            .WithOutputFrom(addUp)
            .WithTelemetry("FanIn")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}

internal sealed partial class AddUp(int expectedParts) : Executor("AddUp")
{
    private readonly List<Refund> _parts = [];

    // Edge mesajları birleştirmez: handler her parça için bir kez çalışır.
    [MessageHandler(Yield = [typeof(Refund)])]
    private async ValueTask HandleAsync(Refund part, IWorkflowContext context, CancellationToken cancellationToken)
    {
        _parts.Add(part);

        if (_parts.Count == expectedParts)
        {
            await context.YieldOutputAsync(part with { Amount = _parts.Sum(item => item.Amount) }, cancellationToken);
        }
    }
}
