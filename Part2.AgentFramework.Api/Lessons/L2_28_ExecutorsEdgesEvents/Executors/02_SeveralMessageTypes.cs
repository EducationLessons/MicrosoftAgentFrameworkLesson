// Tek executor, iki mesaj türü: framework her mesaj için doğru handler'ı seçer.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Executors;

public static class SeveralMessageTypes
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/several-message-types/order", RefundOrderAsync);
        lesson.MapGet("/several-message-types/gift-card", RefundGiftCardAsync);
    }

    private async static Task<IResult> RefundOrderAsync(int orderId, CancellationToken cancellationToken)
    {
        return Shop.FindOrder(orderId) is { } order
            ? Results.Ok(await RunAsync(order, cancellationToken))
            : Shop.OrderNotFound(orderId);
    }

    private static Task<RunReport> RefundGiftCardAsync(decimal balance, CancellationToken cancellationToken)
    {
        return RunAsync(new GiftCard(balance), cancellationToken);
    }

    // İki endpoint de aynı workflow'u çalıştırır. Yalnızca mesajın türü farklıdır.
    private async static Task<RunReport> RunAsync<TMessage>(TMessage message, CancellationToken cancellationToken)
        where TMessage : notnull
    {
        var writeRefundText = new WriteRefundText(currency: "EUR");

        Workflow workflow = new WorkflowBuilder(writeRefundText)
            .WithOutputFrom(writeRefundText)
            .WithTelemetry("SeveralMessageTypes")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, message, cancellationToken: cancellationToken);

        return RunReport.From(run);
    }
}

internal sealed partial class WriteRefundText(string currency) : Executor("WriteRefundText")
{
    [MessageHandler]
    private string HandleOrder(Order order, IWorkflowContext context)
    {
        return $"{order.Product}: {order.Price} {currency} karta iade edilir.";
    }

    [MessageHandler]
    private string HandleGiftCard(GiftCard giftCard, IWorkflowContext context)
    {
        return $"Hediye kartı: {giftCard.Balance} {currency} yeni bir karta yüklenir.";
    }
}

public record GiftCard(decimal Balance);
