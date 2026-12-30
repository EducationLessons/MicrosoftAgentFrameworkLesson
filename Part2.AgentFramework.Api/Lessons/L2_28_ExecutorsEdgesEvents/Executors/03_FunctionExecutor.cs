// Fonksiyon olarak executor: küçük bir adım için sınıf gerekmez.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Executors;

public static class FunctionExecutor
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/function-executor", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        // Parametre türü girdi, dönüş türü ise mesaj olarak gönderilen sonuçtur.
        Func<Order, Refund> calculate = item => new Refund(item.Id, item.Price - 5);

        // Fonksiyonun kendi adı yoktur, bu yüzden kimliği siz verirsiniz.
        ExecutorBinding calculateRefund = calculate.BindAsExecutor("CalculateRefund");

        Workflow workflow = new WorkflowBuilder(calculateRefund)
            .WithOutputFrom(calculateRefund)
            .WithTelemetry("FunctionExecutor")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}
