// 02 ve 03 numaralı dosyaların workflow'u: iadeyi kaydeder, yöneticiye sorar, sonra öder veya reddeder.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class RefundWorkflow
{
    // Her çağrı aynı graph'ı aynı kimliklerle kurar. Yoksa eski bir checkpoint uymaz.
    public static Workflow Create()
    {
        var registerRefund = new RegisterRefund();
        var finishRefund = new FinishRefund();

        // Biri soruya true veya false ile yanıt verene kadar workflow burada durur.
        var askManager = RequestPort.Create<RefundQuestion, bool>("AskManager");

        return new WorkflowBuilder(registerRefund)
            .AddEdge(registerRefund, askManager)
            .AddEdge(askManager, finishRefund)
            .WithOutputFrom(finishRefund)
            .WithTelemetry("Refund")
            .Build();
    }
}

internal sealed class RegisterRefund() : Executor<Order, RefundQuestion>("RegisterRefund")
{
    public override async ValueTask<RefundQuestion> HandleAsync(Order message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        await context.QueueStateUpdateAsync("order", message, scopeName: "Refund", cancellationToken);

        return new RefundQuestion($"{message.DaysSinceDelivery} gün önce teslim edilen {message.Product} için {message.Price} EUR iade edilsin mi?");
    }
}

internal sealed class FinishRefund() : Executor<bool, string>("FinishRefund")
{
    public override async ValueTask<string> HandleAsync(bool message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        // Yöneticinin yanıtı yalnızca true veya false'tur. Sipariş state'ten gelir.
        Order? order = await context.ReadStateAsync<Order>("order", scopeName: "Refund", cancellationToken);

        return message
            ? $"{order!.Product} için {order.Price} EUR ödendi."
            : $"{order!.Product} için iade reddedildi.";
    }
}

public record RefundQuestion(string Text);
