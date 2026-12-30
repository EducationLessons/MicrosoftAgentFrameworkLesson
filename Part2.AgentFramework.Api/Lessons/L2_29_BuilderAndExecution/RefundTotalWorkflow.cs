// 04 ve 05 numaralı dosyaların çalıştırdığı workflow: ürün fiyatı ile kargo ücretini AddUp toplar.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class RefundTotalWorkflow
{
    // Çağıran, AddUp'ın nasıl bağlanacağını seçer. Diğer executor'lar hiçbir şey saklamaz.
    public static Workflow Create(ExecutorBinding addUp)
    {
        Func<Order, Order> register = order => order;
        Func<Order, decimal> product = order => order.Price;
        Func<Order, decimal> shipping = Shop.ShippingCost;

        // threadsafe: birden çok çalıştırma bu fonksiyonu aynı anda kullanabilir.
        ExecutorBinding registerReturn = register.BindAsExecutor("RegisterReturn", threadsafe: true);
        ExecutorBinding productPrice = product.BindAsExecutor("ProductPrice", threadsafe: true);
        ExecutorBinding shippingCost = shipping.BindAsExecutor("ShippingCost", threadsafe: true);

        return new WorkflowBuilder(registerReturn)
            .AddFanOutEdge(registerReturn, [productPrice, shippingCost])
            .AddFanInBarrierEdge([productPrice, shippingCost], addUp)
            .WithOutputFrom(addUp)
            .WithTelemetry("RefundTotal")
            .Build();
    }

    // Factory: framework her çalıştırma için yeni bir AddUp oluşturur.
    public static ExecutorBinding AddUpFactory()
    {
        Func<string, string, ValueTask<AddUp>> create = (_, _) => ValueTask.FromResult(new AddUp());

        return create.BindExecutor("AddUp");
    }
}

// Bir çalıştırmada iki kez çağrılır. Bu yüzden ara toplamı bir property'de saklar: bu, executor'ın state'idir.
internal class AddUp(bool shareable = false) : Executor<decimal, decimal>("AddUp", declareCrossRunShareable: shareable)
{
    protected decimal Total { get; set; }

    public override ValueTask<decimal> HandleAsync(decimal message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        Total += message;
        return ValueTask.FromResult(Total);
    }
}

// Framework, bir çalıştırma dispose edilince ResetAsync'i çağırır.
internal sealed class ResettableAddUp : AddUp, IResettableExecutor
{
    public ValueTask ResetAsync()
    {
        Total = 0;
        return ValueTask.CompletedTask;
    }
}
