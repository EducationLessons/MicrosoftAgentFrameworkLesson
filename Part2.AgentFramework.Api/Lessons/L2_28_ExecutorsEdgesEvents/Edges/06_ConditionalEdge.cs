// Koşullu edge: mesaj yalnızca koşul doğruysa geçer.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;

public static class ConditionalEdge
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/conditional-edge", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, DeadlineCheck> check = item => new DeadlineCheck(item, InTime: item.DaysSinceDelivery <= 30);
        Func<DeadlineCheck, string> accept = result => $"{result.Order.Product}: iade kabul edildi.";
        Func<DeadlineCheck, string> refuse = result => $"{result.Order.Product}: 30 günlük süre geçmiş.";

        ExecutorBinding checkDeadline = check.BindAsExecutor("CheckDeadline");
        ExecutorBinding acceptReturn = accept.BindAsExecutor("AcceptReturn");
        ExecutorBinding refuseReturn = refuse.BindAsExecutor("RefuseReturn");

        // Her koşul ayrı ayrı denetlenir. İkisi de yanlışsa workflow burada sessizce biter.
        Workflow workflow = new WorkflowBuilder(checkDeadline)
            .AddEdge<DeadlineCheck>(checkDeadline, acceptReturn, result => result is { InTime: true })
            .AddEdge<DeadlineCheck>(checkDeadline, refuseReturn, result => result is { InTime: false })
            .WithOutputFrom(acceptReturn, refuseReturn)
            .WithTelemetry("ConditionalEdge")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}

public record DeadlineCheck(Order Order, bool InTime);
