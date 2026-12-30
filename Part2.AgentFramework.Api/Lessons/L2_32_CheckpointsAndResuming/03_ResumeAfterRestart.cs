// Devam etme: son checkpoint'i dosyalardan yükler ve yöneticinin yanıtını workflow'a verir.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class ResumeAfterRestart
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/refunds/{runId:guid}/decision", DecideAsync);
    }

    private async static Task<IResult> DecideAsync(Guid runId, bool approved, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(CheckpointFiles.Folder(runId)))
        {
            return Results.Problem($"{runId} numaralı çalıştırma bulunamadı.", statusCode: StatusCodes.Status404NotFound);
        }

        using var store = CheckpointFiles.Open(runId);
        var checkpoints = CheckpointManager.CreateJson(store);
        CheckpointInfo? latest = await checkpoints.GetLatestCheckpointAsync(runId.ToString(), cancellationToken);

        // Yeni bir workflow nesnesi, eskisinin durduğu yerden devam eder. Lockstep, yapılacak iş kalmadıysa da geri döner.
        await using Run run = await InProcessExecution.Lockstep
            .WithCheckpointing(checkpoints)
            .ResumeAsync(RefundWorkflow.Create(), latest!, cancellationToken);

        // Açık soru checkpoint'in parçasıdır, bu yüzden framework onu yeniden sorar.
        if (run.OutgoingEvents.OfType<RequestInfoEvent>().SingleOrDefault() is not { } waiting)
        {
            return Results.Problem("Bu iade için karar zaten verildi.", statusCode: StatusCodes.Status409Conflict);
        }

        await run.ResumeAsync([waiting.Request.CreateResponse(approved)], cancellationToken);

        return Results.Ok(new FinishedRefund(runId, run.ReadOutput(), run.Checkpoints.Count));
    }
}

public record FinishedRefund(Guid RunId, string Result, int Checkpoints);
