// Executors ve Edges örneklerinin ortak yanıtı: hangi executor'lar çalıştı, workflow ne üretti.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents;

public record RunReport(string[] Executors, object?[] Outputs)
{
    public static RunReport From(Run run)
    {
        // Bir executor hata verirse RunAsync exception fırlatmaz. Hata bir event olarak gelir.
        if (run.OutgoingEvents.OfType<WorkflowErrorEvent>().FirstOrDefault() is { } error)
        {
            throw new InvalidOperationException("Workflow hata verdi.", error.Exception);
        }

        return new RunReport(
            [.. run.OutgoingEvents.OfType<ExecutorInvokedEvent>().Select(invoked => invoked.ExecutorId)],
            [.. run.OutgoingEvents.OfType<WorkflowOutputEvent>().Select(output => output.Data)]);
    }
}
