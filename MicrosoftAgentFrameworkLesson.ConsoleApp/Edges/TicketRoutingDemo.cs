using Microsoft.Agents.AI.Workflows;

namespace MicrosoftAgentFrameworkLesson.ConsoleApp.Edges;

// ── Data Models ──────────────────────────────────────────

public sealed class Ticket
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty; // Low | Normal | High | Critical
}

public sealed class ClassifiedTicket
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string AssignedTeam { get; set; } = string.Empty;
    public override string ToString() => $"#{Id} [{Priority}] {Subject} → {AssignedTeam}";
}

// ── Executors ────────────────────────────────────────────

/// <summary>Classifies a ticket by priority and assigns a team.</summary>
internal sealed class ClassifierExecutor()
    : Executor<Ticket, ClassifiedTicket>("Classifier")
{
    public override ValueTask<ClassifiedTicket> HandleAsync(
        Ticket ticket, IWorkflowContext ctx, CancellationToken ct = default)
    {
        string team = ticket.Priority switch
        {
            "Critical" => "Escalation",
            "High"     => "Senior",
            "Normal"   => "General",
            _          => "Self-Service"
        };

        return ValueTask.FromResult(new ClassifiedTicket
        {
            Id = ticket.Id,
            Subject = ticket.Subject,
            Priority = ticket.Priority,
            AssignedTeam = team
        });
    }
}

/// <summary>Leaf executor that returns a workflow output string.</summary>
internal sealed class SelfServiceExecutor()
    : Executor<ClassifiedTicket, string>("SelfService")
{
    public override ValueTask<string> HandleAsync(
        ClassifiedTicket t, IWorkflowContext ctx, CancellationToken ct = default)
        => ValueTask.FromResult($"[SELF-SERVICE] Ticket #{t.Id} auto-replied.");
}

internal sealed class GeneralExecutor()
    : Executor<ClassifiedTicket, string>("General")
{
    public override ValueTask<string> HandleAsync(
        ClassifiedTicket t, IWorkflowContext ctx, CancellationToken ct = default)
        => ValueTask.FromResult($"[GENERAL] Ticket #{t.Id} assigned to general queue.");
}

internal sealed class SeniorExecutor()
    : Executor<ClassifiedTicket, string>("Senior")
{
    public override ValueTask<string> HandleAsync(
        ClassifiedTicket t, IWorkflowContext ctx, CancellationToken ct = default)
        => ValueTask.FromResult($"[SENIOR] Ticket #{t.Id} assigned to senior engineer.");
}

internal sealed class EscalationExecutor()
    : Executor<ClassifiedTicket, string>("Escalation")
{
    public override ValueTask<string> HandleAsync(
        ClassifiedTicket t, IWorkflowContext ctx, CancellationToken ct = default)
        => ValueTask.FromResult($"[ESCALATION] Ticket #{t.Id} paged on-call team!");
}

internal sealed class LoggerExecutor()
    : Executor<ClassifiedTicket, string>("Logger")
{
    public override ValueTask<string> HandleAsync(
        ClassifiedTicket t, IWorkflowContext ctx, CancellationToken ct = default)
        => ValueTask.FromResult($"[LOG] Ticket #{t.Id} ({t.Priority}) \u2192 {t.AssignedTeam}");
}

// ── Condition helper ─────────────────────────────────────

internal static class TicketConditions
{
    public static Func<object?, bool> PriorityIs(string priority) =>
        msg => msg is ClassifiedTicket t && t.Priority == priority;
}

// ── Demo Runner ──────────────────────────────────────────

public static class TicketRoutingDemo
{
    public static async Task RunAsync()
    {
        await Demo1_DirectEdge();
        await Demo2_ConditionalEdge();
        await Demo3_SwitchCase();
        await Demo4_FanOut();
    }

    // ─────────────────────────────────────────────────────
    // Demo 1: Direct Edge  (Classifier → Logger)
    // ─────────────────────────────────────────────────────
    private static async Task Demo1_DirectEdge()
    {
        Console.WriteLine("── Demo 1: Direct Edge ──");

        var classifier = new ClassifierExecutor().BindExecutor();
        var logger     = new LoggerExecutor().BindExecutor();

        var workflow = new WorkflowBuilder(classifier)
            .AddEdge(classifier, logger)
            .WithOutputFrom(logger)
            .Build();

        Run run = await InProcessExecution.RunAsync(
            workflow,
            new Ticket { Id = 1, Subject = "Printer jam", Priority = "Normal" });

        PrintOutputs(run);
        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 2: Conditional Edges  (High → Senior, Normal → General)
    // ─────────────────────────────────────────────────────
    private static async Task Demo2_ConditionalEdge()
    {
        Console.WriteLine("── Demo 2: Conditional Edges ──");

        Workflow BuildWorkflow()
        {
            var classifier = new ClassifierExecutor().BindExecutor();
            var senior     = new SeniorExecutor().BindExecutor();
            var general    = new GeneralExecutor().BindExecutor();

            return new WorkflowBuilder(classifier)
                .AddEdge(classifier, senior,  condition: TicketConditions.PriorityIs("High"))
                .AddEdge(classifier, general, condition: TicketConditions.PriorityIs("Normal"))
                .WithOutputFrom(senior, general)
                .Build();
        }

        Run r1 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 2, Subject = "VPN down", Priority = "High" });
        PrintOutputs(r1);

        Run r2 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 3, Subject = "Password reset", Priority = "Normal" });
        PrintOutputs(r2);

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 3: Switch-Case Edge
    // ─────────────────────────────────────────────────────
    private static async Task Demo3_SwitchCase()
    {
        Console.WriteLine("── Demo 3: Switch-Case Edge ──");

        Workflow BuildWorkflow()
        {
            var classifier  = new ClassifierExecutor().BindExecutor();
            var selfService = new SelfServiceExecutor().BindExecutor();
            var general     = new GeneralExecutor().BindExecutor();
            var senior      = new SeniorExecutor().BindExecutor();
            var escalation  = new EscalationExecutor().BindExecutor();

            var builder = new WorkflowBuilder(classifier);
            builder.AddSwitch(classifier, sw => sw
                .AddCase(TicketConditions.PriorityIs("Critical"), escalation)
                .AddCase(TicketConditions.PriorityIs("High"),     senior)
                .AddCase(TicketConditions.PriorityIs("Normal"),   general)
                .WithDefault(selfService)
            )
            .WithOutputFrom(selfService, general, senior, escalation);

            return builder.Build();
        }

        Run r1 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 4, Subject = "Server fire", Priority = "Critical" });
        PrintOutputs(r1);

        Run r2 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 5, Subject = "Slow laptop", Priority = "Low" });
        PrintOutputs(r2);

        Console.WriteLine();
    }

    // ─────────────────────────────────────────────────────
    // Demo 4: Fan-Out (Multi-Selection)
    // Critical → Escalation + Logger, High → Senior + Logger, Others → General
    // ─────────────────────────────────────────────────────
    private static async Task Demo4_FanOut()
    {
        Console.WriteLine("── Demo 4: Fan-Out (Multi-Selection) ──");

        Workflow BuildWorkflow()
        {
            var classifier  = new ClassifierExecutor().BindExecutor();
            var escalation  = new EscalationExecutor().BindExecutor();
            var senior      = new SeniorExecutor().BindExecutor();
            var general     = new GeneralExecutor().BindExecutor();
            var logger      = new LoggerExecutor().BindExecutor();

            // Target indices: 0=Escalation  1=Senior  2=General  3=Logger
            Func<ClassifiedTicket?, int, IEnumerable<int>> selector = (ticket, _) =>
            {
                if (ticket is null) return [2];
                return ticket.Priority switch
                {
                    "Critical" => [0, 3],   // escalation + logger
                    "High"     => [1, 3],   // senior     + logger
                    _          => [2]       // general only
                };
            };

            var builder = new WorkflowBuilder(classifier);
            builder.AddFanOutEdge(classifier,
                targets: [escalation, senior, general, logger],
                targetSelector: selector)
            .WithOutputFrom(escalation, senior, general, logger);

            return builder.Build();
        }

        Run r1 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 6, Subject = "Database crash", Priority = "Critical" });
        PrintOutputs(r1);

        Run r2 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 7, Subject = "Email lag", Priority = "High" });
        PrintOutputs(r2);

        Run r3 = await InProcessExecution.RunAsync(
            BuildWorkflow(),
            new Ticket { Id = 8, Subject = "New mouse", Priority = "Normal" });
        PrintOutputs(r3);
    }

    // ── Helper ───────────────────────────────────────────
    private static void PrintOutputs(Run run)
    {
        foreach (WorkflowEvent evt in run.OutgoingEvents)
        {
            switch (evt)
            {
                case ExecutorInvokedEvent inv:
                    Console.WriteLine($"  [START]  {inv.ExecutorId}");
                    break;
                case ExecutorCompletedEvent comp:
                    Console.WriteLine($"  [DONE]   {comp.ExecutorId}");
                    break;
                case WorkflowOutputEvent e:
                    Console.WriteLine($"  [OUTPUT] {e.Data}");
                    break;
                case WorkflowErrorEvent err:
                    Console.WriteLine($"  [ERROR]  {err.Exception?.Message}");
                    break;
                default:
                    Console.WriteLine($"  [EVENT]  {evt.GetType().Name}");
                    break;
            }
        }
    }
}
