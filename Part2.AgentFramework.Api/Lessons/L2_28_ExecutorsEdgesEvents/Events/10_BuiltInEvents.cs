// Hazır event'ler: executor başladı, bitti ya da hata verdi, workflow bir çıktı üretti.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Events;

public static class BuiltInEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/built-in-events", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, Refund> calculate = item => new Refund(item.Id, item.Price - 5);
        Func<Refund, string> pay = refund => refund.Amount <= 200
            ? $"{refund.Amount} EUR ödendi."
            : throw new InvalidOperationException($"{refund.Amount} EUR, 200 EUR'luk sınırın üstünde.");

        ExecutorBinding calculateRefund = calculate.BindAsExecutor("CalculateRefund");
        ExecutorBinding payRefund = pay.BindAsExecutor("PayRefund");

        Workflow workflow = new WorkflowBuilder(calculateRefund)
            .AddEdge(calculateRefund, payRefund)
            .WithOutputFrom(payRefund)
            .WithTelemetry("BuiltInEvents")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(run.OutgoingEvents.Select(Describe).OfType<string>());
    }

    // Her event kendi türüyle gelir. İlgilenmediğiniz türleri atlarsınız.
    private static string? Describe(WorkflowEvent workflowEvent) => workflowEvent switch
    {
        ExecutorInvokedEvent invoked => $"{invoked.ExecutorId} başladı: {invoked.Data}",
        ExecutorCompletedEvent completed => $"{completed.ExecutorId} bitti: {completed.Data}",
        ExecutorFailedEvent failed => $"{failed.ExecutorId} hata verdi: {failed.Data?.Message}",
        WorkflowOutputEvent output => $"Çıktı: {output.Data}",
        WorkflowErrorEvent error => $"Workflow durdu: {error.Exception?.Message}",
        _ => null
    };
}
