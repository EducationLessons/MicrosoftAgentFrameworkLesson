// Sub-workflow: hazır bir workflow, başka bir workflow'un içinde tek bir executor gibi çalışır.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class SubWorkflow
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/sub-workflow", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Func<Order, Order> register = item => item;
        Func<Refund, string> write = refund => $"İade tutarı: {refund.Amount} EUR";

        ExecutorBinding registerReturn = register.BindAsExecutor("RegisterReturn");
        ExecutorBinding refundRules = CreateRefundRules().BindAsExecutor("RefundRules");
        ExecutorBinding writeEmail = write.BindAsExecutor("WriteEmail");

        Workflow workflow = new WorkflowBuilder(registerReturn)
            .AddEdge(registerReturn, refundRules)
            .AddEdge(refundRules, writeEmail)
            .WithOutputFrom(writeEmail)
            .WithTelemetry("Parent")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        return Results.Ok(new SubWorkflowReport(
            run.ReadOutputs<string>().Single(),
            [.. run.OutgoingEvents.OfType<ExecutorInvokedEvent>().Select(invoked => invoked.ExecutorId)]));
    }

    // Kendi başına da çalışabilen bir workflow. Çıktısı, dışarıdaki workflow'da mesaj olur.
    private static Workflow CreateRefundRules()
    {
        Func<Order, Refund> check = Shop.CheckRefund;
        Func<Refund, Refund> deduct = refund => refund with { Amount = Math.Max(0, refund.Amount - 5) };

        ExecutorBinding checkRefund = check.BindAsExecutor("CheckRefund");
        ExecutorBinding deductFee = deduct.BindAsExecutor("DeductReturnFee");

        return new WorkflowBuilder(checkRefund)
            .AddEdge(checkRefund, deductFee)
            .WithOutputFrom(deductFee)
            .WithTelemetry("RefundRules")
            .Build();
    }
}

public record SubWorkflowReport(string Email, string[] Executors);
