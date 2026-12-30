// Superstep'ler: aynı turda ne paralel çalışır, sonuç bir sonraki executor'a ne zaman ulaşır.

using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class Supersteps
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/supersteps", RunAsync);
    }

    private async static Task<IResult> RunAsync(int orderId, CancellationToken cancellationToken, bool combined = false)
    {
        if (Shop.FindOrder(orderId) is not { } order)
        {
            return Shop.OrderNotFound(orderId);
        }

        Workflow workflow = combined ? ReturnWorkflow.CreateCombined() : ReturnWorkflow.Create();
        List<string> timeline = [];
        var watch = Stopwatch.StartNew();

        await using StreamingRun run = await InProcessExecution.RunStreamingAsync(workflow, order, cancellationToken: cancellationToken);

        await foreach (WorkflowEvent workflowEvent in run.WatchStreamAsync(cancellationToken))
        {
            if (Describe(workflowEvent) is { } text)
            {
                timeline.Add($"{watch.ElapsedMilliseconds,4} ms  {text}");
            }
        }

        return Results.Ok(timeline);
    }

    private static string? Describe(WorkflowEvent workflowEvent) => workflowEvent switch
    {
        SuperStepStartedEvent step => $"--- superstep {step.StepNumber} ---",
        ExecutorInvokedEvent invoked => $"{invoked.ExecutorId} başladı",
        WorkflowOutputEvent output => $"{output.ExecutorId} çıktı verdi",
        WorkflowErrorEvent => "workflow hata verdi",
        _ => null
    };
}
