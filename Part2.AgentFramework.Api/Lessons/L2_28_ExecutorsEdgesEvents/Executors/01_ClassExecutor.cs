// Sınıf olarak executor: [MessageHandler] ile işaretlenmiş bir metot, bir mesaj türünü işler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Executors;

public static class ClassExecutor
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/class-executor", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var calculateRefund = new CalculateRefund(returnFee: 5);

        // En küçük workflow: tek bir executor. Dönüş değeri workflow'un çıktısı olur.
        Workflow workflow = new WorkflowBuilder(calculateRefund)
            .WithOutputFrom(calculateRefund)
            .WithTelemetry("ClassExecutor")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}

// "partial" zorunludur: source generator, handler'ı kaydeden kodu sınıfın diğer yarısına yazar.
internal sealed partial class CalculateRefund(decimal returnFee) : Executor("CalculateRefund")
{
    // İlk parametre, bu executor'ın hangi mesajı kabul ettiğini belirler.
    [MessageHandler]
    private Refund Handle(Order order, IWorkflowContext context)
    {
        return new Refund(order.Id, order.Price - returnFee);
    }
}
