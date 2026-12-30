// Fan-out: tek mesaj birden çok executor'a gider, hangilerine gideceğini bir seçici belirler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Edges;

public static class FanOut
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/fan-out", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, Order> register = item => item;
        Func<Order, string> email = item => $"E-posta gönderildi: {item.Product} iadesi alındı.";
        Func<Order, string> inspect = item => $"{item.Product} için uzman incelemesi planlandı.";

        ExecutorBinding registerReturn = register.BindAsExecutor("RegisterReturn");
        ExecutorBinding emailCustomer = email.BindAsExecutor("EmailCustomer");
        ExecutorBinding planInspection = inspect.BindAsExecutor("PlanInspection");

        // Seçici, hedef listesindeki sıra numaralarını döndürür: 0 emailCustomer, 1 planInspection.
        Workflow workflow = new WorkflowBuilder(registerReturn)
            .AddFanOutEdge<Order>(
                registerReturn,
                targets: [emailCustomer, planInspection],
                targetSelector: (item, _) => item is { Price: >= 200 } ? [0, 1] : [0])
            .WithOutputFrom(emailCustomer, planInspection)
            .WithTelemetry("FanOut")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(RunReport.From(run));
    }
}
