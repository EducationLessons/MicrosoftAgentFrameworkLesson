// İlk workflow: çalıştırılır, bitmesi beklenir ve çıktısı okunur. Model yoktur.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Overview;

public static class FirstWorkflow
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/first-workflow", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        Workflow workflow = RefundWorkflow.Create();

        // Workflow'u çalıştırır ve durana kadar bekler.
        await using Run run = await InProcessExecution.RunAsync(workflow, orderId, cancellationToken: cancellationToken);

        // Bir executor hata verirse RunAsync exception fırlatmaz. Hata bir event olarak gelir.
        if (run.OutgoingEvents.OfType<WorkflowErrorEvent>().Any())
        {
            return Results.Problem($"{orderId} numaralı siparişin iadesi kontrol edilemedi.", statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        WorkflowOutputEvent output = run.OutgoingEvents.OfType<WorkflowOutputEvent>().Single();

        return Results.Ok(output.As<RefundDecision>());
    }
}
