// WorkflowOverviewDemo.cs
// Demonstrates Microsoft Agent Framework Workflows core concepts:
// Executors, Edges, Conditional Routing, Events, and Streaming Execution.
//
// Scenario: A parcel sorting centre.
// 1. A parcel arrives with a destination and weight.
// 2. WeighExecutor classifies it as heavy (>10 kg) or light.
// 3. Conditional edges route the result:
//    - Heavy → FreightExecutor  → workflow output
//    - Light → ExpressExecutor  → workflow output
// 4. Events are consumed in real-time via streaming.

using Microsoft.Agents.AI.Workflows;

// ── Data Model ──────────────────────────────────────────

public sealed class Parcel
{
    public string Destination { get; set; } = string.Empty;
    public double WeightKg { get; set; }
}

public sealed class SortResult
{
    public string Destination { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public bool IsHeavy { get; set; }
}

// ── Executors ───────────────────────────────────────────

internal sealed partial class WeighExecutor() : Executor("Weigh")
{
    [MessageHandler]
    private ValueTask<SortResult> HandleAsync(Parcel parcel, IWorkflowContext ctx)
    {
        var result = new SortResult
        {
            Destination = parcel.Destination,
            WeightKg = parcel.WeightKg,
            IsHeavy = parcel.WeightKg > 10
        };
        return ValueTask.FromResult(result);
    }
}

internal sealed partial class FreightExecutor() : Executor("Freight")
{
    [MessageHandler]
    private async ValueTask HandleAsync(SortResult r, IWorkflowContext ctx)
        => await ctx.YieldOutputAsync($"[FREIGHT] {r.WeightKg} kg → {r.Destination}");
}

internal sealed partial class ExpressExecutor() : Executor("Express")
{
    [MessageHandler]
    private async ValueTask HandleAsync(SortResult r, IWorkflowContext ctx)
        => await ctx.YieldOutputAsync($"[EXPRESS] {r.WeightKg} kg → {r.Destination}");
}

// ── Condition ───────────────────────────────────────────

static class ParcelConditions
{
    public static Func<object?, bool> IsHeavy(bool expected) =>
        msg => msg is SortResult s && s.IsHeavy == expected;
}

// ── Workflow Builder & Execution ────────────────────────

public static class Program
{
    private static async Task Main()
    {
        var weigh   = new WeighExecutor();
        var freight = new FreightExecutor();
        var express = new ExpressExecutor();

        var workflow = new WorkflowBuilder(weigh)
            .AddEdge(weigh, freight, condition: ParcelConditions.IsHeavy(expected: true))
            .AddEdge(weigh, express, condition: ParcelConditions.IsHeavy(expected: false))
            .WithOutputFrom(freight, express)
            .Build<Parcel>();

        // Heavy parcel
        Console.WriteLine("=== Parcel #1 (Heavy) ===");
        await RunAndPrintAsync(workflow, new Parcel { Destination = "Berlin", WeightKg = 24.5 });

        // Light parcel
        Console.WriteLine();
        Console.WriteLine("=== Parcel #2 (Light) ===");
        await RunAndPrintAsync(workflow, new Parcel { Destination = "Rome", WeightKg = 3.2 });
    }

    private static async Task RunAndPrintAsync(Workflow<Parcel> workflow, Parcel parcel)
    {
        StreamingRun run = await InProcessExecution.StreamAsync(workflow, parcel);
        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent e:
                    Console.WriteLine($"  [EVENT]  Executor started : {e.ExecutorId}");
                    break;
                case ExecutorCompletedEvent e:
                    Console.WriteLine($"  [EVENT]  Executor done    : {e.ExecutorId}");
                    break;
                case WorkflowOutputEvent e:
                    Console.WriteLine($"  [OUTPUT] {e.Data}");
                    break;
                case WorkflowErrorEvent e:
                    Console.WriteLine($"  [ERROR]  {e.Exception}");
                    break;
            }
        }
    }
}

// Expected output:
// === Parcel #1 (Heavy) ===
//   [EVENT]  Executor started : Weigh
//   [EVENT]  Executor done    : Weigh
//   [EVENT]  Executor started : Freight
//   [EVENT]  Executor done    : Freight
//   [OUTPUT] [FREIGHT] 24.5 kg → Berlin
//
// === Parcel #2 (Light) ===
//   [EVENT]  Executor started : Weigh
//   [EVENT]  Executor done    : Weigh
//   [EVENT]  Executor started : Express
//   [EVENT]  Executor done    : Express
//   [OUTPUT] [EXPRESS] 3.2 kg → Rome
