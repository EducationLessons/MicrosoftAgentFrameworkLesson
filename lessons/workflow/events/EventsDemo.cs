// EventsDemo.cs
// Demonstrates Microsoft Agent Framework Workflow Events:
// 1. Built-in Event Types (ExecutorInvokedEvent, ExecutorCompletedEvent, WorkflowOutputEvent, etc.)
// 2. Consuming Events via streaming (WatchStreamAsync)
// 3. Custom Events (defining and emitting your own event types)
//
// Scenario: Restaurant Order Processing
// 1. An order arrives with a dish name and quantity.
// 2. KitchenExecutor validates and prepares the order.
// 3. QualityCheckExecutor inspects and scores the dish.
// 4. Custom events are emitted at each stage for observability.

using Microsoft.Agents.AI.Workflows;

// ── Data Models ──────────────────────────────────────────

public sealed class FoodOrder
{
    public int OrderId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public sealed class PreparedDish
{
    public int OrderId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Chef { get; set; } = string.Empty;
    public TimeSpan CookTime { get; set; }
}

public sealed class QualityReport
{
    public int OrderId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public int Score { get; set; }          // 1-10
    public string Verdict { get; set; } = string.Empty;
    public override string ToString() =>
        $"Order #{OrderId} '{DishName}' — Score: {Score}/10 — {Verdict}";
}

// ── Custom Events ────────────────────────────────────────

/// <summary>Fired when the kitchen starts preparing a dish.</summary>
internal sealed class CookingStartedEvent(string message) : WorkflowEvent(message) { }

/// <summary>Fired when a quality check is performed.</summary>
internal sealed class QualityCheckedEvent(string message) : WorkflowEvent(message) { }

// ── Executors ────────────────────────────────────────────

internal sealed partial class KitchenExecutor() : Executor("Kitchen")
{
    [MessageHandler]
    private async ValueTask<PreparedDish> HandleAsync(FoodOrder order, IWorkflowContext ctx)
    {
        // Emit a custom event before starting work
        await ctx.AddEventAsync(
            new CookingStartedEvent($"Chef started preparing '{order.DishName}' x{order.Quantity}"));

        // Simulate cook-time assignment based on quantity
        var cookTime = TimeSpan.FromMinutes(order.Quantity * 5);
        string chef = order.Quantity > 3 ? "Head Chef" : "Line Cook";

        return new PreparedDish
        {
            OrderId = order.OrderId,
            DishName = order.DishName,
            Quantity = order.Quantity,
            Chef = chef,
            CookTime = cookTime
        };
    }
}

internal sealed partial class QualityCheckExecutor() : Executor("QualityCheck")
{
    [MessageHandler]
    private async ValueTask HandleAsync(PreparedDish dish, IWorkflowContext ctx)
    {
        // Score based on cook time and chef
        int score = dish.Chef == "Head Chef" ? 9 : 7;
        string verdict = score >= 8 ? "Excellent — ready to serve" : "Good — needs garnish";

        // Emit a custom event
        await ctx.AddEventAsync(
            new QualityCheckedEvent($"Quality check: '{dish.DishName}' scored {score}/10"));

        // Yield the final workflow output
        var report = new QualityReport
        {
            OrderId = dish.OrderId,
            DishName = dish.DishName,
            Score = score,
            Verdict = verdict
        };

        await ctx.YieldOutputAsync(report.ToString());
    }
}

// ── Demo Runner ──────────────────────────────────────────

public static class Program
{
    public static async Task Main()
    {
        Console.WriteLine("=== Microsoft Agent Framework — Events Demo ===");
        Console.WriteLine();

        await Demo1_ConsumeBuiltInEvents();
        await Demo2_ConsumeCustomEvents();
        await Demo3_FilterSpecificEvents();
    }

    // ─────────────────────────────────────────────────────
    // Demo 1: Consuming Built-in Events via Streaming
    // Shows: ExecutorInvokedEvent, ExecutorCompletedEvent,
    //        WorkflowOutputEvent, SuperStepStartedEvent, SuperStepCompletedEvent
    // ─────────────────────────────────────────────────────
    private static async Task Demo1_ConsumeBuiltInEvents()
    {
        Console.WriteLine("── Demo 1: Built-in Events (Streaming) ──");

        var kitchen = new KitchenExecutor().BindExecutor();
        var quality = new QualityCheckExecutor().BindExecutor();

        var workflow = new WorkflowBuilder(kitchen)
            .AddEdge(kitchen, quality)
            .WithOutputFrom(quality)
            .Build();

        var order = new FoodOrder { OrderId = 101, DishName = "Margherita Pizza", Quantity = 2 };

        var run = InProcessExecution.StreamAsync(workflow, order);

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case SuperStepStartedEvent:
                    Console.WriteLine("  [SUPERSTEP] ── step started ──");
                    break;
                case ExecutorInvokedEvent inv:
                    Console.WriteLine($"  [INVOKED]   {inv.ExecutorId}");
                    break;
                case ExecutorCompletedEvent comp:
                    Console.WriteLine($"  [COMPLETED] {comp.ExecutorId} → {comp.Data}");
                    break;
                case SuperStepCompletedEvent:
                    Console.WriteLine("  [SUPERSTEP] ── step completed ──");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT]    {output.Data}");
                    break;
                case WorkflowErrorEvent error:
                    Console.WriteLine($"  [ERROR]     {error.Exception?.Message}");
                    break;
            }
        }

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 2: Custom Events (CookingStartedEvent, QualityCheckedEvent)
    // Shows how AddEventAsync emits custom events that appear in the stream
    // ─────────────────────────────────────────────────────
    private static async Task Demo2_ConsumeCustomEvents()
    {
        Console.WriteLine("── Demo 2: Custom Events ──");

        var kitchen = new KitchenExecutor().BindExecutor();
        var quality = new QualityCheckExecutor().BindExecutor();

        var workflow = new WorkflowBuilder(kitchen)
            .AddEdge(kitchen, quality)
            .WithOutputFrom(quality)
            .Build();

        var order = new FoodOrder { OrderId = 202, DishName = "Beef Stew", Quantity = 5 };

        var run = InProcessExecution.StreamAsync(workflow, order);

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case CookingStartedEvent cook:
                    Console.WriteLine($"  [CUSTOM:COOKING]  {cook.Data}");
                    break;
                case QualityCheckedEvent qc:
                    Console.WriteLine($"  [CUSTOM:QUALITY]  {qc.Data}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT]          {output.Data}");
                    break;
            }
        }

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 3: Filtering Specific Events
    // Shows how to listen for only the events you care about
    // ─────────────────────────────────────────────────────
    private static async Task Demo3_FilterSpecificEvents()
    {
        Console.WriteLine("── Demo 3: Filtering Specific Events ──");

        var kitchen = new KitchenExecutor().BindExecutor();
        var quality = new QualityCheckExecutor().BindExecutor();

        var workflow = new WorkflowBuilder(kitchen)
            .AddEdge(kitchen, quality)
            .WithOutputFrom(quality)
            .Build();

        var order = new FoodOrder { OrderId = 303, DishName = "Caesar Salad", Quantity = 1 };

        var run = InProcessExecution.StreamAsync(workflow, order);

        int eventCount = 0;

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            eventCount++;

            // Only react to outputs and errors — ignore everything else
            if (evt is WorkflowOutputEvent output)
            {
                Console.WriteLine($"  [RESULT] {output.Data}");
            }
            else if (evt is WorkflowErrorEvent error)
            {
                Console.WriteLine($"  [ERROR]  {error.Exception?.Message}");
            }
        }

        Console.WriteLine($"  (Total events received: {eventCount} — only output/error were displayed)");
        Console.WriteLine();
    }
}
