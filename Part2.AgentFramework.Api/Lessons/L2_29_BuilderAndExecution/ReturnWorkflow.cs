// 02 ve 03 numaralı dosyaların çalıştırdığı workflow: iki bağımsız yol, biri hızlı biri yavaş.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class ReturnWorkflow
{
    // Hızlı yol iki executor'dır: CheckRefund, sonra WriteEmail.
    public static Workflow Create()
    {
        ExecutorBinding registerReturn = Bind("RegisterReturn", milliseconds: 0);
        ExecutorBinding askWarehouse = Bind("AskWarehouse", milliseconds: 1000);
        ExecutorBinding checkRefund = Bind("CheckRefund", milliseconds: 100);
        ExecutorBinding writeEmail = Bind("WriteEmail", milliseconds: 100);

        return new WorkflowBuilder(registerReturn)
            .AddFanOutEdge(registerReturn, [checkRefund, askWarehouse])
            .AddEdge(checkRefund, writeEmail)
            .WithOutputFrom(checkRefund, writeEmail, askWarehouse)
            .WithTelemetry("Return")
            .Build();
    }

    // Hızlı yol tek executor'dır ve iki işi arka arkaya yapar.
    public static Workflow CreateCombined()
    {
        ExecutorBinding registerReturn = Bind("RegisterReturn", milliseconds: 0);
        ExecutorBinding askWarehouse = Bind("AskWarehouse", milliseconds: 1000);
        ExecutorBinding checkAndWrite = Bind("CheckRefundAndWriteEmail", milliseconds: 200);

        return new WorkflowBuilder(registerReturn)
            .AddFanOutEdge(registerReturn, [checkAndWrite, askWarehouse])
            .WithOutputFrom(checkAndWrite, askWarehouse)
            .WithTelemetry("ReturnCombined")
            .Build();
    }

    // Yalnızca süre önemlidir: her adım bekler ve siparişi değiştirmeden iletir.
    private static ExecutorBinding Bind(string id, int milliseconds)
    {
        Func<Order, CancellationToken, ValueTask<Order>> work = async (order, cancellationToken) =>
        {
            await Task.Delay(milliseconds, cancellationToken);
            return order;
        };

        return work.BindAsExecutor(id);
    }
}
