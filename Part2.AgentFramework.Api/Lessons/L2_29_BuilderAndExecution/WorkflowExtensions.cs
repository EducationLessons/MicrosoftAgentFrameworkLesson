// Dersin ortak iki yardımcısı: workflow'u trace'te gösterir ve çalıştırmanın çıktılarını okur.

using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

internal static class WorkflowExtensions
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static ActivitySource Source = new(typeof(WorkflowExtensions).Assembly.GetName().Name!);

    public static WorkflowBuilder WithTelemetry(this WorkflowBuilder builder, string name)
    {
        return builder.WithName(name).WithOpenTelemetry(activitySource: Source);
    }

    // Bir executor hata verirse RunAsync exception fırlatmaz. Hata bir event olarak gelir.
    public static T[] ReadOutputs<T>(this Run run)
    {
        if (run.OutgoingEvents.OfType<WorkflowErrorEvent>().FirstOrDefault() is { } error)
        {
            throw new InvalidOperationException("Workflow hata verdi.", error.Exception);
        }

        return [.. run.OutgoingEvents.OfType<WorkflowOutputEvent>().Select(output => output.Data).OfType<T>()];
    }
}
