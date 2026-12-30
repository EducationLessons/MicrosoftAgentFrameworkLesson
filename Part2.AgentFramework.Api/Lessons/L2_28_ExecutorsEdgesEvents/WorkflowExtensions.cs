// Dersin workflow'larını trace'te görünür yapar.

using System.Diagnostics;
using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents;

internal static class WorkflowExtensions
{
    // ServiceDefaults, uygulamanın adını taşıyan kaynaktan gelen trace'leri zaten dışa aktarır.
    private readonly static ActivitySource Source = new(typeof(WorkflowExtensions).Assembly.GetName().Name!);

    // Workflow'a bir ad verir, çalıştırmayı ve her executor'ı birer span olarak kaydeder.
    public static WorkflowBuilder WithTelemetry(this WorkflowBuilder builder, string name)
    {
        return builder.WithName(name).WithOpenTelemetry(activitySource: Source);
    }
}
