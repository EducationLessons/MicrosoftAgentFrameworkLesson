// Paylaşılan state: bir executor siparişi saklar, sonraki executor okur. Aralarındaki mesaj yalnızca bir bool'dur.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class SharedState
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/shared-state", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var checkRefund = new CheckRefund();
        var writeEmail = new WriteEmail();

        Workflow workflow = new WorkflowBuilder(checkRefund)
            .AddEdge(checkRefund, writeEmail)
            .WithOutputFrom(writeEmail)
            .WithTelemetry("SharedState")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(new RefundEmail(run.ReadOutput()));
    }
}

internal sealed class CheckRefund() : Executor<Order, bool>("CheckRefund")
{
    public override async ValueTask<bool> HandleAsync(Order message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        // Scope adı, değeri diğer executor'lara da görünür yapar.
        await context.QueueStateUpdateAsync("order", message, scopeName: "Refund", cancellationToken);

        return message.DaysSinceDelivery <= 30;
    }
}

internal sealed class WriteEmail() : Executor<bool, string>("WriteEmail")
{
    public override async ValueTask<string> HandleAsync(bool message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        // Aynı anahtar ve aynı scope adı aynı değeri verir.
        Order? order = await context.ReadStateAsync<Order>("order", scopeName: "Refund", cancellationToken);

        return message
            ? $"{order!.Product}: {order.Price} EUR iade ediyoruz."
            : $"{order!.Product}: {order.DaysSinceDelivery} gün sonra iade yapılmaz.";
    }
}

public record RefundEmail(string Email);
