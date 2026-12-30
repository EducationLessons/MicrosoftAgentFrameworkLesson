// Checkpoint kaydetme: workflow yöneticinin sorusuna kadar çalışır, geldiği nokta dosyalarda durur.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class SaveCheckpoints
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/refunds", StartAsync);
    }

    private async static Task<IResult> StartAsync(int orderId, CancellationToken cancellationToken)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        var runId = Guid.NewGuid();
        using var store = CheckpointFiles.Open(runId);
        var checkpoints = CheckpointManager.CreateJson(store);

        // Bir CheckpointManager verilince framework her superstep'ten sonra bir checkpoint kaydeder.
        await using Run run = await InProcessExecution.RunAsync(
            RefundWorkflow.Create(), order, checkpoints, sessionId: runId.ToString(), cancellationToken);

        RequestInfoEvent waiting = run.OutgoingEvents.OfType<RequestInfoEvent>().Single();
        waiting.Request.TryGetDataAs(out RefundQuestion? question);

        return Results.Ok(new WaitingRefund(runId, question!.Text, run.Checkpoints.Count, CheckpointFiles.Folder(runId)));
    }
}

public record WaitingRefund(Guid RunId, string Question, int Checkpoints, string Folder);
