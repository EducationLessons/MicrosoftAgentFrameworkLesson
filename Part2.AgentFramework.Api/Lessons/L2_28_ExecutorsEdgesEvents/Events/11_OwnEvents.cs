// Kendi event'leriniz: bir executor, çalışırken ne yaptığını bildirir.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Events;

public static class OwnEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/own-events", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var inspectItem = new InspectItem(stepDuration: TimeSpan.Zero);

        Workflow workflow = new WorkflowBuilder(inspectItem)
            .WithOutputFrom(inspectItem)
            .WithTelemetry("OwnEvents")
            .Build();

        await using Run run = await InProcessExecution.RunAsync(workflow, order, cancellationToken: cancellationToken);

        // Kendi event'leriniz hazır event'lerle aynı listededir. Türüne göre seçersiniz.
        return Results.Ok(run.OutgoingEvents
            .OfType<InspectionStepEvent>()
            .Select(inspection => new InspectionStep(inspection.Step, inspection.Percent)));
    }
}

public record InspectionStep(string Step, int Percent);
