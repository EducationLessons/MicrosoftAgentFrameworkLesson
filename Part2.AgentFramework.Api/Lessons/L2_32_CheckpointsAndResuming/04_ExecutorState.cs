// Executor'ın alanları: checkpoint'e ancak executor onları kendisi kaydederse girerler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_32_CheckpointsAndResuming;

public static class ExecutorState
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/executor-state", CompareAsync);
    }

    private async static Task<ParcelReport> CompareAsync(CancellationToken cancellationToken)
    {
        return new ParcelReport(
            OnlyField: await ReceiveTwoParcelsAsync(() => new ReceiveParcels(), cancellationToken),
            SavedField: await ReceiveTwoParcelsAsync(() => new SavedReceiveParcels(), cancellationToken));
    }

    private async static Task<string> ReceiveTwoParcelsAsync(Func<ReceiveParcels> create, CancellationToken cancellationToken)
    {
        // Bu örnek API'yi yeniden başlatmaz, bu yüzden bellek yeterlidir.
        var checkpoints = CheckpointManager.CreateInMemory();

        await using Run monday = await InProcessExecution.RunAsync(
            CreateWorkflow(create()), "masa tablası", checkpoints, cancellationToken: cancellationToken);

        // Yeniden başlatma sonrasındaki gibi yeni nesneler. İki çalıştırmayı yalnızca checkpoint bağlar.
        await using Run friday = await InProcessExecution.Lockstep
            .WithCheckpointing(checkpoints)
            .ResumeAsync(CreateWorkflow(create()), monday.LastCheckpoint!, cancellationToken);
        await friday.ResumeAsync<string>(cancellationToken, "ayaklar");

        return friday.ReadOutput();
    }

    private static Workflow CreateWorkflow(ReceiveParcels receiveParcels)
    {
        return new WorkflowBuilder(receiveParcels).WithOutputFrom(receiveParcels).WithTelemetry("Parcels").Build();
    }
}

internal class ReceiveParcels() : Executor<string, string>("ReceiveParcels")
{
    protected string[] Parcels { get; set; } = [];

    public override ValueTask<string> HandleAsync(string message, IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        Parcels = [.. Parcels, message];
        return ValueTask.FromResult($"Gelenler: {string.Join(", ", Parcels)}");
    }
}

internal sealed class SavedReceiveParcels : ReceiveParcels
{
    // Her checkpoint'ten önce çalışır: alanı state'e kopyalar.
    protected override ValueTask OnCheckpointingAsync(IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        return context.QueueStateUpdateAsync("parcels", Parcels, cancellationToken);
    }

    // Checkpoint yüklendikten sonra çalışır: state'i alana geri kopyalar.
    protected override async ValueTask OnCheckpointRestoredAsync(IWorkflowContext context, CancellationToken cancellationToken = default)
    {
        Parcels = await context.ReadStateAsync<string[]>("parcels", cancellationToken) ?? [];
    }
}

public record ParcelReport(string OnlyField, string SavedField);
