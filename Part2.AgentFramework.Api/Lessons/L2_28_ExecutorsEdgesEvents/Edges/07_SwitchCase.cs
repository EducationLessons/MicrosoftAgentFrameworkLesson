// Switch-case: durumlar sırayla denenir ve ilk uyan kazanır.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;

public static class SwitchCase
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/switch-case", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        // Bu executor siparişi değiştirmeden iletir. Kararı switch verir.
        Func<Order, Order> register = item => item;
        Func<Order, string> keep = item => $"{item.Product} sizde kalabilir.";
        Func<Order, string> post = item => $"{item.Product} için kargo etiketi hazır.";
        Func<Order, string> pickUp = item => $"{item.Product} evinizden alınacak.";

        ExecutorBinding registerReturn = register.BindAsExecutor("RegisterReturn");
        ExecutorBinding keepItem = keep.BindAsExecutor("KeepItem");
        ExecutorBinding sendByPost = post.BindAsExecutor("SendByPost");
        ExecutorBinding pickUpItem = pickUp.BindAsExecutor("PickUpItem");

        // 45 EUR'luk bir sipariş iki duruma da uyar, ama yalnızca ilki çalışır.
        Workflow workflow = new WorkflowBuilder(registerReturn)
            .AddSwitch(registerReturn, route => route
                .AddCase<Order>(item => item is { Price: < 50 }, keepItem)
                .AddCase<Order>(item => item is { Price: < 200 }, sendByPost)
                .WithDefault(pickUpItem))
            .WithOutputFrom(keepItem, sendByPost, pickUpItem)
            .WithTelemetry("SwitchCase")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}
