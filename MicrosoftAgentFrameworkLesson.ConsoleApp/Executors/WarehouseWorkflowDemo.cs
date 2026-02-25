using Microsoft.Agents.AI.Workflows;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Executors;

// ── Data Models ──────────────────────────────────────────

public sealed class ShipmentItem
{
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public double WeightKg { get; set; }
}

public sealed class InspectionResult
{
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public string Grade { get; set; } = string.Empty;
}

public sealed class ShelfLabel
{
    public string LabelText { get; set; } = string.Empty;
    public override string ToString() => LabelText;
}

// ── Executor 1: ShipmentItem → InspectionResult ─────────

/// <summary>
/// Receives a ShipmentItem, assigns a quality grade, returns InspectionResult.
/// Uses Executor&lt;TIn, TOut&gt; — return value auto-forwarded downstream.
/// </summary>
internal sealed class ReceivingDockExecutor()
    : Executor<ShipmentItem, InspectionResult>("ReceivingDock")
{
    public override ValueTask<InspectionResult> HandleAsync(
        ShipmentItem item, IWorkflowContext context, CancellationToken ct = default)
    {
        string grade = item.WeightKg switch
        {
            <= 5.0 => "A",
            <= 20.0 => "B",
            _ => "C"
        };

        return ValueTask.FromResult(new InspectionResult
        {
            Sku = item.Sku,
            ProductName = item.ProductName,
            TotalQuantity = item.Quantity,
            Grade = grade
        });
    }
}

// ── Executor 2: InspectionResult → ShelfLabel ───────────

/// <summary>
/// Assigns a warehouse shelf location based on grade.
/// </summary>
internal sealed class ShelfAssignmentExecutor()
    : Executor<InspectionResult, ShelfLabel>("ShelfAssignment")
{
    public override ValueTask<ShelfLabel> HandleAsync(
        InspectionResult result, IWorkflowContext context, CancellationToken ct = default)
    {
        string location = result.Grade switch
        {
            "A" => "Aisle-1 Rack-A",
            "B" => "Aisle-2 Rack-B",
            _ => "Aisle-3 Rack-C"
        };

        return ValueTask.FromResult(new ShelfLabel
        {
            LabelText = $"[{result.Sku}] {result.ProductName} | Qty:{result.TotalQuantity} Grade:{result.Grade} -> {location}"
        });
    }
}

// ── Runner ───────────────────────────────────────────────

public static class WarehouseWorkflowDemo
{
    /// <summary>Builds a fresh Dock → Shelf workflow.</summary>
    private static (Workflow workflow, ExecutorBinding lastExecutor) BuildWarehouseWorkflow()
    {
        var dock = new ReceivingDockExecutor().BindExecutor();
        var shelf = new ShelfAssignmentExecutor().BindExecutor();

        var wf = new WorkflowBuilder(dock)
            .AddEdge(dock, shelf)
            .WithOutputFrom(shelf)
            .Build();

        return (wf, shelf);
    }

    public static async Task RunAsync()
    {
        // ── Demo 1: Lightweight item (Grade A) ──
        Console.WriteLine("── Demo 1: Lightweight Item (Grade A) ──");

        var (wf1, _) = BuildWarehouseWorkflow();
        Run run1 = await InProcessExecution.RunAsync(
            wf1,
            new ShipmentItem { ProductName = "Wireless Keyboard", Sku = "KB-7720", Quantity = 150, WeightKg = 3.2 });

        foreach (WorkflowEvent evt in run1.OutgoingEvents)
        {
            switch (evt)
            {
                case ExecutorInvokedEvent e:
                    Console.WriteLine($"  [START]  {e.ExecutorId}");
                    break;
                case ExecutorCompletedEvent e:
                    Console.WriteLine($"  [DONE]   {e.ExecutorId}");
                    break;
                case WorkflowOutputEvent e:
                    Console.WriteLine($"  [OUTPUT] {e.Data}");
                    break;
            }
        }

        // ── Demo 2: Heavy item (Grade C) ──
        Console.WriteLine();
        Console.WriteLine("── Demo 2: Heavy Item (Grade C) ──");

        var (wf2, _) = BuildWarehouseWorkflow();
        Run run2 = await InProcessExecution.RunAsync(
            wf2,
            new ShipmentItem { ProductName = "Industrial Generator", Sku = "GEN-9900", Quantity = 5, WeightKg = 85.0 });

        foreach (WorkflowEvent evt in run2.OutgoingEvents)
        {
            switch (evt)
            {
                case ExecutorInvokedEvent e:
                    Console.WriteLine($"  [START]  {e.ExecutorId}");
                    break;
                case ExecutorCompletedEvent e:
                    Console.WriteLine($"  [DONE]   {e.ExecutorId}");
                    break;
                case WorkflowOutputEvent e:
                    Console.WriteLine($"  [OUTPUT] {e.Data}");
                    break;
            }
        }

        // ── Demo 3: Function-based executor (BindAsExecutor) ──
        Console.WriteLine();
        Console.WriteLine("── Demo 3: Function-Based Executor ──");

        Func<string, string> toTag = sku =>
            $"TAG-{sku.Replace("-", "").ToUpperInvariant()}-{DateTime.UtcNow:yyyyMMdd}";
        var tagBinding = toTag.BindAsExecutor("TagGenerator");

        Func<string, string> format = tag => $"[LABEL] {tag}";
        var fmtBinding = format.BindAsExecutor("Formatter");

        var tagWorkflow = new WorkflowBuilder(tagBinding)
            .AddEdge(tagBinding, fmtBinding)
            .WithOutputFrom(fmtBinding)
            .Build();

        Run run3 = await InProcessExecution.RunAsync(tagWorkflow, "KB-7720");
        foreach (WorkflowEvent evt in run3.OutgoingEvents)
        {
            if (evt is WorkflowOutputEvent o)
                Console.WriteLine($"  [OUTPUT] {o.Data}");
        }
    }
}
