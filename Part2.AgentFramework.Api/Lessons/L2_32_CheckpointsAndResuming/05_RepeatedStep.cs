// Bir adım iki kez çalışabilir: ödeme yapar, checkpoint'ten önce çalıştırma durur, devam edince yeniden öder.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class RepeatedStep
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeated-step", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, bool useKey, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var bank = new Bank();
        var checkpoints = CheckpointManager.CreateInMemory();

        // PayRefund öder ve sonra hata verir, bu yüzden superstep'i için checkpoint oluşmaz.
        await using Run failed = await InProcessExecution.RunAsync(
            CreateWorkflow(bank, useKey, failAfterPayment: true), order, checkpoints, cancellationToken: cancellationToken);

        // Son checkpoint ödemeden öncesine aittir. PayRefund yeniden çalışır.
        await using Run resumed = await InProcessExecution.ResumeAsync(
            CreateWorkflow(bank, useKey, failAfterPayment: false), failed.LastCheckpoint!, checkpoints, cancellationToken);

        return Results.Ok(new PaymentReport(resumed.ReadOutput(), bank.Payments));
    }

    private static Workflow CreateWorkflow(Bank bank, bool useKey, bool failAfterPayment)
    {
        Func<Order, Order> register = order => order;
        Func<Order, string> pay = order =>
        {
            // Anahtar siparişten geldiği için her denemede aynıdır.
            bank.Pay(order.Price, key: useKey ? $"refund-{order.Id}" : Guid.NewGuid().ToString());

            return failAfterPayment
                ? throw new InvalidOperationException("Bağlantı koptu.")
                : $"{order.Product} için iade tamamlandı.";
        };

        ExecutorBinding registerRefund = register.BindAsExecutor("RegisterRefund");
        ExecutorBinding payRefund = pay.BindAsExecutor("PayRefund");

        return new WorkflowBuilder(registerRefund)
            .AddEdge(registerRefund, payRefund)
            .WithOutputFrom(payRefund)
            .WithTelemetry("RepeatedStep")
            .Build();
    }
}

// Her anahtarı yalnızca bir kez kabul eden bir ödeme servisinin yerine geçer.
internal sealed class Bank
{
    private readonly HashSet<string> _keys = [];

    public List<decimal> Payments { get; } = [];

    public void Pay(decimal amount, string key)
    {
        if (_keys.Add(key))
        {
            Payments.Add(amount);
        }
    }
}

public record PaymentReport(string Result, List<decimal> Payments);
