// Web API'de paylaşım: tek workflow nesnesi, bütün HTTP isteklerine aynı anda hizmet eder.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class SharedWorkflow
{
    // Uygulama boyunca bir kez oluşturulur. State saklayan AddUp bir factory'den gelir.
    private readonly static Workflow RefundTotal = RefundTotalWorkflow.Create(RefundTotalWorkflow.AddUpFactory());

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/shared-workflow", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        // InProcessExecution.RunAsync, aynı anda gelen ikinci istekte hata verirdi.
        await using Run run = await InProcessExecution.Concurrent.RunAsync(RefundTotal, order, cancellationToken: cancellationToken);

        return Results.Ok(new Refund(order.Id, run.ReadOutputs<decimal>().Last()));
    }
}
