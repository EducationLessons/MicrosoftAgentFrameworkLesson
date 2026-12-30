// Event'leri, gerçekleştikleri anda server-sent events ile çağırana gönderir.

using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Events;

public static class StreamEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-events", Stream);
    }

    private static IResult Stream(int orderId, CancellationToken cancellationToken)
    {
        return Shop.FindOrder(orderId) is { } order
            ? Results.ServerSentEvents(StreamRunAsync(order, cancellationToken))
            : Shop.OrderNotFound(orderId);
    }

    private async static IAsyncEnumerable<SseItem<InspectionUpdate>> StreamRunAsync(
        Order order,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var inspectItem = new InspectItem(stepDuration: TimeSpan.FromSeconds(1));

        Workflow workflow = new WorkflowBuilder(inspectItem)
            .WithOutputFrom(inspectItem)
            .WithTelemetry("StreamEvents")
            .Build();

        // RunAsync workflow'un bitmesini bekler. RunStreamingAsync beklemez.
        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, order, cancellationToken: cancellationToken);

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            // Framework'ün event'lerini değil, kendi küçük türünüzü gönderin.
            switch (workflowEvent)
            {
                case InspectionStepEvent inspection:
                    yield return new SseItem<InspectionUpdate>(new InspectionUpdate(inspection.Step, inspection.Percent), "step");
                    break;
                case WorkflowOutputEvent output:
                    yield return new SseItem<InspectionUpdate>(new InspectionUpdate($"{output.Data}", 100), "result");
                    break;
                case WorkflowErrorEvent:
                    yield return new SseItem<InspectionUpdate>(new InspectionUpdate("İnceleme yapılamadı.", 0), "error");
                    break;
            }
        }
    }
}

public record InspectionUpdate(string Text, int Percent);
