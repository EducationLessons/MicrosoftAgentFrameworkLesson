// WorkflowOverviewDemo.cs
// Demonstrates Microsoft Agent Framework Workflows core concepts:
// Executors, Edges, Conditional Routing, Events, and Workflow Execution.
//
// Scenario: A library book return processing system.
// 1. A book is returned and received by the intake executor.
// 2. The intake executor inspects the book condition and produces an InspectionReport.
// 3. Based on the condition, the workflow routes:
//    - Damaged books → RepairDeskExecutor → output
//    - Good condition books → ShelfRestocker → output
// 4. Events are consumed in real-time via streaming.

using System.Text.Json.Serialization;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

// ───────────────────────────────────────────────────────
// 1. DATA MODELS
// ───────────────────────────────────────────────────────

/// <summary>
/// Represents a returned library book entering the workflow.
/// </summary>
public sealed class ReturnedBook
{
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
}

/// <summary>
/// The result of inspecting the returned book.
/// </summary>
public sealed class InspectionReport
{
    [JsonPropertyName("is_damaged")]
    public bool IsDamaged { get; set; }

    [JsonPropertyName("damage_description")]
    public string DamageDescription { get; set; } = string.Empty;

    [JsonPropertyName("book_title")]
    public string BookTitle { get; set; } = string.Empty;

    [JsonPropertyName("isbn")]
    public string Isbn { get; set; } = string.Empty;
}

// ───────────────────────────────────────────────────────
// 2. EXECUTORS
// ───────────────────────────────────────────────────────

/// <summary>
/// Intake executor: receives a ReturnedBook, inspects it, and produces an InspectionReport.
/// Demonstrates a basic executor with a single MessageHandler.
/// </summary>
internal sealed partial class BookIntakeExecutor() : Executor("BookIntakeExecutor")
{
    [MessageHandler]
    private ValueTask<InspectionReport> HandleAsync(ReturnedBook book, IWorkflowContext context)
    {
        // Simulate inspection: books with "torn" or "stain" in the title are damaged.
        bool damaged = book.Title.Contains("torn", StringComparison.OrdinalIgnoreCase)
                    || book.Title.Contains("stain", StringComparison.OrdinalIgnoreCase);

        var report = new InspectionReport
        {
            IsDamaged = damaged,
            DamageDescription = damaged ? "Cover damage detected during intake inspection." : string.Empty,
            BookTitle = book.Title,
            Isbn = book.Isbn
        };

        return ValueTask.FromResult(report);
    }
}

/// <summary>
/// Handles damaged books — sends them to the repair desk.
/// Demonstrates an executor that yields workflow output.
/// </summary>
internal sealed partial class RepairDeskExecutor() : Executor("RepairDeskExecutor")
{
    [MessageHandler]
    private async ValueTask HandleAsync(InspectionReport report, IWorkflowContext context)
    {
        string notice = $"[REPAIR] \"{report.BookTitle}\" (ISBN: {report.Isbn}) "
                      + $"sent to repair desk. Reason: {report.DamageDescription}";

        await context.YieldOutputAsync(notice);
    }
}

/// <summary>
/// Handles books in good condition — returns them to the shelf.
/// </summary>
internal sealed partial class ShelfRestockerExecutor() : Executor("ShelfRestockerExecutor")
{
    [MessageHandler]
    private async ValueTask HandleAsync(InspectionReport report, IWorkflowContext context)
    {
        string notice = $"[SHELF] \"{report.BookTitle}\" (ISBN: {report.Isbn}) "
                      + "returned to shelf. Status: Good condition.";

        await context.YieldOutputAsync(notice);
    }
}

// ───────────────────────────────────────────────────────
// 3. CONDITION FUNCTIONS
// ───────────────────────────────────────────────────────

/// <summary>
/// Provides condition functions for conditional edge routing.
/// </summary>
internal static class BookConditions
{
    /// <summary>
    /// Creates a condition that checks whether the book is damaged or not.
    /// </summary>
    public static Func<object?, bool> IsDamaged(bool expected) =>
        message => message is InspectionReport report && report.IsDamaged == expected;
}

// ───────────────────────────────────────────────────────
// 4. WORKFLOW BUILDER & EXECUTION
// ───────────────────────────────────────────────────────

public static class Program
{
    private static async Task Main()
    {
        // Create executor instances
        var intake = new BookIntakeExecutor();
        var repairDesk = new RepairDeskExecutor();
        var shelfRestocker = new ShelfRestockerExecutor();

        // Build the workflow graph with conditional edges
        var workflow = new WorkflowBuilder(intake)
            // Damaged path: route to repair desk when IsDamaged = true
            .AddEdge(intake, repairDesk, condition: BookConditions.IsDamaged(expected: true))
            // Good condition path: route to shelf restocker when IsDamaged = false
            .AddEdge(intake, shelfRestocker, condition: BookConditions.IsDamaged(expected: false))
            // Define which executors produce workflow outputs
            .WithOutputFrom(repairDesk, shelfRestocker)
            .Build<ReturnedBook>();

        // --- Process a damaged book ---
        Console.WriteLine("=== Processing Book Return #1 ===");
        var damagedBook = new ReturnedBook
        {
            Title = "The Torn Pages of History",
            Isbn = "978-0-1234-5678-9",
            MemberName = "Alice Johnson"
        };

        StreamingRun run1 = await InProcessExecution.StreamAsync(workflow, damagedBook);
        await foreach (WorkflowEvent evt in run1.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent invoked:
                    Console.WriteLine($"  [EVENT] Executor started: {invoked.ExecutorId}");
                    break;
                case ExecutorCompletedEvent completed:
                    Console.WriteLine($"  [EVENT] Executor completed: {completed.ExecutorId}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT] {output.Data}");
                    break;
                case WorkflowErrorEvent error:
                    Console.WriteLine($"  [ERROR] {error.Exception}");
                    break;
            }
        }

        // --- Process a book in good condition ---
        Console.WriteLine();
        Console.WriteLine("=== Processing Book Return #2 ===");
        var goodBook = new ReturnedBook
        {
            Title = "Introduction to Algorithms",
            Isbn = "978-0-2620-3384-8",
            MemberName = "Bob Martinez"
        };

        StreamingRun run2 = await InProcessExecution.StreamAsync(workflow, goodBook);
        await foreach (WorkflowEvent evt in run2.WatchStreamAsync())
        {
            switch (evt)
            {
                case ExecutorInvokedEvent invoked:
                    Console.WriteLine($"  [EVENT] Executor started: {invoked.ExecutorId}");
                    break;
                case ExecutorCompletedEvent completed:
                    Console.WriteLine($"  [EVENT] Executor completed: {completed.ExecutorId}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT] {output.Data}");
                    break;
                case WorkflowErrorEvent error:
                    Console.WriteLine($"  [ERROR] {error.Exception}");
                    break;
            }
        }
    }
}

// Expected output:
// === Processing Book Return #1 ===
//   [EVENT] Executor started: BookIntakeExecutor
//   [EVENT] Executor completed: BookIntakeExecutor
//   [EVENT] Executor started: RepairDeskExecutor
//   [EVENT] Executor completed: RepairDeskExecutor
//   [OUTPUT] [REPAIR] "The Torn Pages of History" (ISBN: 978-0-1234-5678-9) sent to repair desk. Reason: Cover damage detected during intake inspection.
//
// === Processing Book Return #2 ===
//   [EVENT] Executor started: BookIntakeExecutor
//   [EVENT] Executor completed: BookIntakeExecutor
//   [EVENT] Executor started: ShelfRestockerExecutor
//   [EVENT] Executor completed: ShelfRestockerExecutor
//   [OUTPUT] [SHELF] "Introduction to Algorithms" (ISBN: 978-0-2620-3384-8) returned to shelf. Status: Good condition.
