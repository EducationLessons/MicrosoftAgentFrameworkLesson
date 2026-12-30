// Çalıştırmanın iki yolu: RunAsync sonuna kadar bekler, RunStreamingAsync ilk sonucu hemen verir.

using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class WaysToRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ways-to-run", CompareAsync);
    }

    private async static Task<IResult> CompareAsync(int orderId, CancellationToken cancellationToken)
    {
        return Shop.FindOrder(orderId) is { } order
            ? Results.Ok(new[] { await RunToEndAsync(order, cancellationToken), await StreamAsync(order, cancellationToken) })
            : Shop.OrderNotFound(orderId);
    }

    private async static Task<RunTimes> RunToEndAsync(Order order, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();

        // Bu satır, workflow durana kadar bekler. İlk çıktıyı da ancak ondan sonra görürsünüz.
        await using Run run = await InProcessExecution.RunAsync(ReturnWorkflow.Create(), order, cancellationToken: cancellationToken);
        _ = run.OutgoingEvents.OfType<WorkflowOutputEvent>().First();

        return new RunTimes("RunAsync", watch.ElapsedMilliseconds, watch.ElapsedMilliseconds);
    }

    private async static Task<RunTimes> StreamAsync(Order order, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();
        long? firstOutput = null;

        // Bu satır beklemez. Workflow arka planda çalışır ve event'ler tek tek gelir.
        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(ReturnWorkflow.Create(), order, cancellationToken: cancellationToken);

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            if (workflowEvent is WorkflowOutputEvent)
            {
                firstOutput ??= watch.ElapsedMilliseconds;
            }
        }

        return new RunTimes("RunStreamingAsync", firstOutput, watch.ElapsedMilliseconds);
    }
}

public record RunTimes(string Method, long? FirstOutputMs, long EndMs);
