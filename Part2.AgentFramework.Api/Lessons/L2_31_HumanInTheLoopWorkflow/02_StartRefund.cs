// İlk istek: iadeyi başlatır. Yönetici gerekiyorsa çalıştırma bellekte bekler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

public static class StartRefund
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-refund", StartAsync);
    }

    private async static Task<IResult> StartAsync(int orderId, CancellationToken cancellationToken, int secondsToAnswer = 600)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        // Burada "await using" yok: dispose edilen bir çalıştırma devam edemez.
        Run run = await InProcessExecution.RunAsync(RefundWorkflow.Create(), order, cancellationToken: cancellationToken);

        if (RefundWorkflow.FindQuestion(run) is not { } question)
        {
            // Kimsenin karar vermesi gerekmiyor, yani çalıştırma çoktan bitti.
            await using (run)
            {
                return Results.Ok(RefundWorkflow.ReadDecision(run));
            }
        }

        // Bu HTTP isteği şimdi biter, ama çalıştırma bellekte kalır ve bekler.
        WaitingRefund refund = WaitingRefunds.Add(run, question, TimeSpan.FromSeconds(secondsToAnswer));

        return Results.Accepted(value: new RefundWaits(refund.Id, order, refund.AnswerUntil));
    }
}

public record RefundWaits(string RefundId, Order Order, DateTimeOffset AnswerUntil);
