using Microsoft.Agents.AI.Workflows;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Builder;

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

/// <summary>Assigns a letter grade based on raw score.</summary>
internal sealed class GraderExecutor()
    : Executor<ExamSubmission, GradedExam>("Grader")
{
    public override ValueTask<GradedExam> HandleAsync(
        ExamSubmission exam, IWorkflowContext ctx, CancellationToken ct = default)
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

/// <summary>Adds a review comment based on the letter grade.</summary>
internal sealed class ReviewerExecutor()
    : Executor<GradedExam, ReviewedExam>("Reviewer")
{
    public override ValueTask<ReviewedExam> HandleAsync(
        GradedExam exam, IWorkflowContext ctx, CancellationToken ct = default)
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

/// <summary>Produces a certificate string from the reviewed exam.</summary>
internal sealed class CertificateExecutor()
    : Executor<ReviewedExam, string>("Certificate")
{
    public override ValueTask<string> HandleAsync(
        ReviewedExam exam, IWorkflowContext ctx, CancellationToken ct = default)
    {
        string cert = $"[CERTIFICATE] {exam.StudentName} | {exam.Subject} | "
                    + $"Grade: {exam.LetterGrade} | {exam.ReviewComment}";
        return ValueTask.FromResult(cert);
    }
}

/// <summary>Archives the graded exam (used in superstep fan-out demo).</summary>
internal sealed class ArchivistExecutor()
    : Executor<GradedExam, string>("Archivist")
{
    public override ValueTask<string> HandleAsync(
        GradedExam exam, IWorkflowContext ctx, CancellationToken ct = default)
    {
        return ValueTask.FromResult(
            $"[ARCHIVE] {exam.StudentName} — {exam.Subject} — Score {exam.RawScore} ({exam.LetterGrade}) archived.");
    }
}

// ── Demo Runner ──────────────────────────────────────────

public static class ExamWorkflowDemo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Microsoft Agent Framework — Workflow Builder & Execution Demo ===");
        Console.WriteLine();

        await Demo1_BuildAndRun();
        await Demo2_NonStreaming();
        await Demo3_SuperstepFanOut();
    }

    // ─────────────────────────────────────────────────────
    // Demo 1: Build a linear workflow and run it
    // Grader → Reviewer → Certificate
    // ─────────────────────────────────────────────────────
    private static async Task Demo1_BuildAndRun()
    {
        Console.WriteLine("── Demo 1: Linear Workflow ──");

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
            new ExamSubmission { StudentName = "Alice", Subject = "Mathematics", RawScore = 92 });

        PrintOutputsOnly(run);
        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 2: Non-streaming — show all event types
    // ─────────────────────────────────────────────────────
    private static async Task Demo2_NonStreaming()
    {
        Console.WriteLine("── Demo 2: Non-Streaming (All Events) ──");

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
            new ExamSubmission { StudentName = "Bob", Subject = "Physics", RawScore = 55 });

        Console.WriteLine("  (Workflow completed — iterating events)");
        foreach (WorkflowEvent evt in run.OutgoingEvents)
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
    // Demo 3: Superstep fan-out
    // Grader → (Reviewer + Archivist) in the same superstep
    // Reviewer → Certificate in the next superstep
    // ─────────────────────────────────────────────────────
    private static async Task Demo3_SuperstepFanOut()
    {
        Console.WriteLine("── Demo 3: Superstep Fan-Out ──");

        var grader      = new GraderExecutor().BindExecutor();
        var reviewer    = new ReviewerExecutor().BindExecutor();
        var archivist   = new ArchivistExecutor().BindExecutor();
        var certificate = new CertificateExecutor().BindExecutor();

        Workflow workflow = new WorkflowBuilder(grader)
            .AddEdge(grader, reviewer)
            .AddEdge(grader, archivist)           // fan-out
            .AddEdge(reviewer, certificate)
            .WithOutputFrom(certificate, archivist)
            .Build();

        Run run = await InProcessExecution.RunAsync(
            workflow,
            new ExamSubmission { StudentName = "Diana", Subject = "Chemistry", RawScore = 88 });

        // Superstep 1: Grader
        // Superstep 2: Reviewer + Archivist (concurrent — same superstep)
        // Superstep 3: Certificate
        foreach (WorkflowEvent evt in run.OutgoingEvents)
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

        Console.WriteLine();
    }

    // ── Helper ───────────────────────────────────────────

    private static void PrintOutputsOnly(Run run)
    {
        foreach (WorkflowEvent evt in run.OutgoingEvents)
        {
            if (evt is WorkflowOutputEvent output)
                Console.WriteLine($"  {output.Data}");
        }
    }
}
