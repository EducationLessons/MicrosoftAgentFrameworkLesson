// Aynı workflow'u adım adım izler: çalışırken yayınladığı event'leri sırayla listeler.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_27_AgentsVsWorkflows.Overview;

public static class WatchEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/watch-events", RunAsync);
    }

    private async static Task<List<string>> RunAsync(int orderId, CancellationToken cancellationToken)
    {
        List<string> lines = [];

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(
            RefundWorkflow.Create(), orderId, cancellationToken: cancellationToken);

        // Her event, gerçekleştiği anda gelir.
        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            lines.Add(Describe(workflowEvent));
        }

        return lines;
    }

    // Diğer event'lerde yalnızca türün adı yazılır.
    private static string Describe(WorkflowEvent workflowEvent) => workflowEvent switch
    {
        ExecutorInvokedEvent invoked => $"  {invoked.ExecutorId} başladı, girdi: {invoked.Data}",
        ExecutorCompletedEvent completed => $"  {completed.ExecutorId} bitti, sonuç: {completed.Data}",
        ExecutorFailedEvent failed => $"  {failed.ExecutorId} hata verdi: {failed.Data?.Message}",
        WorkflowOutputEvent output => $"  Workflow çıktısı: {output.Data}",
        SuperStepEvent step => $"{step.GetType().Name} {step.StepNumber}",
        _ => workflowEvent.GetType().Name
    };
}
