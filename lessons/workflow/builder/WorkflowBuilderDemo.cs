// WorkflowBuilderDemo.cs
// Demonstrates Microsoft Agent Framework — Workflow Builder & Execution:
// 1. Building Workflows with WorkflowBuilder fluent API + Build<T>() typed workflows
// 2. Non-streaming execution (RunAsync + OutgoingEvents)
// 3. Streaming execution (StreamAsync + WatchStreamAsync)
// 4. Superstep observation — how the BSP model batches execution
//
// Scenario: Student Exam Grading Pipeline
// 1. An ExamSubmission arrives with student name, subject, and raw score.
// 2. GraderExecutor assigns a letter grade (A-F).
// 3. ReviewerExecutor adds a review comment.
// 4. CertificateExecutor produces the final certificate string.
// Fan-out demo: Grader sends to both Reviewer and Archivist in the same superstep.

using Microsoft.Agents.AI.Workflows;

// ── Data Models ──────────────────────────────────────────

public sealed class ExamSubmission
{
    public string StudentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public int RawScore { get; set; }     // 0-100
}

public sealed class GradedExam
{
    public string StudentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public int RawScore { get; set; }
    public string LetterGrade { get; set; } = string.Empty;
}

public sealed class ReviewedExam
{
    public string StudentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string LetterGrade { get; set; } = string.Empty;
    public string ReviewComment { get; set; } = string.Empty;
}

// ── Executors ────────────────────────────────────────────

internal sealed partial class GraderExecutor() : Executor("Grader")
{
    [MessageHandler]
    private ValueTask<GradedExam> HandleAsync(ExamSubmission exam, IWorkflowContext ctx)
    {
        string grade = exam.RawScore switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _     => "F"
        };

        return ValueTask.FromResult(new GradedExam
        {
            StudentName = exam.StudentName,
            Subject = exam.Subject,
            RawScore = exam.RawScore,
            LetterGrade = grade
        });
    }
}

internal sealed partial class ReviewerExecutor() : Executor("Reviewer")
{
    [MessageHandler]
    private ValueTask<ReviewedExam> HandleAsync(GradedExam exam, IWorkflowContext ctx)
    {
        string comment = exam.LetterGrade switch
        {
            "A" => "Outstanding performance!",
            "B" => "Good work, keep it up.",
            "C" => "Satisfactory — room for improvement.",
            "D" => "Below expectations — extra study recommended.",
            _   => "Failed — retake required."
        };

        return ValueTask.FromResult(new ReviewedExam
        {
            StudentName = exam.StudentName,
            Subject = exam.Subject,
            LetterGrade = exam.LetterGrade,
            ReviewComment = comment
        });
    }
}

internal sealed partial class CertificateExecutor() : Executor("Certificate")
{
    [MessageHandler]
    private async ValueTask HandleAsync(ReviewedExam exam, IWorkflowContext ctx)
    {
        string cert = $"[CERTIFICATE] {exam.StudentName} | {exam.Subject} | "
                    + $"Grade: {exam.LetterGrade} | {exam.ReviewComment}";
        await ctx.YieldOutputAsync(cert);
    }
}

/// <summary>Archives the graded exam (used in superstep fan-out demo).</summary>
internal sealed partial class ArchivistExecutor() : Executor("Archivist")
{
    [MessageHandler]
    private async ValueTask HandleAsync(GradedExam exam, IWorkflowContext ctx)
    {
        await ctx.YieldOutputAsync(
            $"[ARCHIVE] {exam.StudentName} — {exam.Subject} — Score {exam.RawScore} ({exam.LetterGrade}) archived.");
    }
}

// ── Demo Runner ──────────────────────────────────────────

public static class Program
{
    public static async Task Main()
    {
        Console.WriteLine("=== Microsoft Agent Framework — Workflow Builder & Execution Demo ===");
        Console.WriteLine();

        await Demo1_BuildTypedWorkflow();
        await Demo2_NonStreamingExecution();
        await Demo3_StreamingExecution();
        await Demo4_SuperstepObservation();
    }

    // ─────────────────────────────────────────────────────
    // Demo 1: Building a Typed Workflow with Build<T>()
    // Shows: WorkflowBuilder fluent API, Build<ExamSubmission>()
    // ─────────────────────────────────────────────────────
    private static async Task Demo1_BuildTypedWorkflow()
    {
        Console.WriteLine("── Demo 1: Typed Workflow (Build<T>) ──");

        // Create executors
        var grader      = new GraderExecutor();
        var reviewer    = new ReviewerExecutor();
        var certificate = new CertificateExecutor();

        // Build typed workflow — compiler knows the input type
        Workflow<ExamSubmission> workflow = new WorkflowBuilder(grader)
            .AddEdge(grader, reviewer)
            .AddEdge(reviewer, certificate)
            .WithOutputFrom(certificate)
            .Build<ExamSubmission>();

        // Run with typed input
        StreamingRun run = await InProcessExecution.StreamAsync(workflow,
            new ExamSubmission { StudentName = "Alice", Subject = "Mathematics", RawScore = 92 });

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            if (evt is WorkflowOutputEvent output)
                Console.WriteLine($"  {output.Data}");
        }

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 2: Non-Streaming Execution (RunAsync)
    // Completes fully, then iterate OutgoingEvents
    // ─────────────────────────────────────────────────────
    private static async Task Demo2_NonStreamingExecution()
    {
        Console.WriteLine("── Demo 2: Non-Streaming (RunAsync) ──");

        var grader      = new GraderExecutor().BindExecutor();
        var reviewer    = new ReviewerExecutor().BindExecutor();
        var certificate = new CertificateExecutor().BindExecutor();

        Workflow workflow = new WorkflowBuilder(grader)
            .AddEdge(grader, reviewer)
            .AddEdge(reviewer, certificate)
            .WithOutputFrom(certificate)
            .Build();

        Run run = await InProcessExecution.RunAsync(
            workflow,
            new ExamSubmission { StudentName = "Bob", Subject = "Physics", RawScore = 74 });

        Console.WriteLine("  (Workflow completed — iterating all events)");
        foreach (WorkflowEvent evt in run.OutgoingEvents)
        {
            switch (evt)
            {
                case ExecutorInvokedEvent inv:
                    Console.WriteLine($"  [INVOKED]   {inv.ExecutorId}");
                    break;
                case ExecutorCompletedEvent comp:
                    Console.WriteLine($"  [COMPLETED] {comp.ExecutorId}");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT]    {output.Data}");
                    break;
            }
        }

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 3: Streaming Execution (StreamAsync + WatchStreamAsync)
    // Events arrive in real-time as the workflow executes
    // ─────────────────────────────────────────────────────
    private static async Task Demo3_StreamingExecution()
    {
        Console.WriteLine("── Demo 3: Streaming (StreamAsync) ──");

        var grader      = new GraderExecutor();
        var reviewer    = new ReviewerExecutor();
        var certificate = new CertificateExecutor();

        Workflow<ExamSubmission> workflow = new WorkflowBuilder(grader)
            .AddEdge(grader, reviewer)
            .AddEdge(reviewer, certificate)
            .WithOutputFrom(certificate)
            .Build<ExamSubmission>();

        StreamingRun run = await InProcessExecution.StreamAsync(workflow,
            new ExamSubmission { StudentName = "Carol", Subject = "History", RawScore = 55 });

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case SuperStepStartedEvent:
                    Console.WriteLine("  ── superstep started ──");
                    break;
                case ExecutorInvokedEvent inv:
                    Console.WriteLine($"  [INVOKED]   {inv.ExecutorId}");
                    break;
                case ExecutorCompletedEvent comp:
                    Console.WriteLine($"  [COMPLETED] {comp.ExecutorId}");
                    break;
                case SuperStepCompletedEvent:
                    Console.WriteLine("  ── superstep completed ──");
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
    // Demo 4: Superstep Observation (Fan-Out)
    // Grader → (Reviewer + Archivist) in the SAME superstep
    // Shows how executors in the same superstep run concurrently
    // ─────────────────────────────────────────────────────
    private static async Task Demo4_SuperstepObservation()
    {
        Console.WriteLine("── Demo 4: Superstep Fan-Out ──");

        var grader      = new GraderExecutor();
        var reviewer    = new ReviewerExecutor();
        var archivist   = new ArchivistExecutor();
        var certificate = new CertificateExecutor();

        // Grader → Reviewer AND Grader → Archivist (fan-out)
        // Reviewer → Certificate (chain continues)
        Workflow<ExamSubmission> workflow = new WorkflowBuilder(grader)
            .AddEdge(grader, reviewer)
            .AddEdge(grader, archivist)           // fan-out: same superstep as reviewer
            .AddEdge(reviewer, certificate)
            .WithOutputFrom(certificate, archivist)
            .Build<ExamSubmission>();

        StreamingRun run = await InProcessExecution.StreamAsync(workflow,
            new ExamSubmission { StudentName = "Diana", Subject = "Chemistry", RawScore = 88 });

        await foreach (WorkflowEvent evt in run.WatchStreamAsync())
        {
            switch (evt)
            {
                case SuperStepStartedEvent:
                    Console.WriteLine("  ── superstep started ──");
                    break;
                case ExecutorInvokedEvent inv:
                    Console.WriteLine($"  [INVOKED]   {inv.ExecutorId}");
                    break;
                case ExecutorCompletedEvent comp:
                    Console.WriteLine($"  [COMPLETED] {comp.ExecutorId}");
                    break;
                case SuperStepCompletedEvent:
                    Console.WriteLine("  ── superstep completed ──");
                    break;
                case WorkflowOutputEvent output:
                    Console.WriteLine($"  [OUTPUT]    {output.Data}");
                    break;
            }
        }

        // Expected superstep layout:
        // Superstep 1: Grader runs
        // Superstep 2: Reviewer + Archivist run concurrently (fan-out)
        // Superstep 3: Certificate runs (after Reviewer completes)
        Console.WriteLine();
    }
}
