// 11 ve 12 numaralı dosyaların ortak event'i ve onu yayınlayan executor.

using Microsoft.Agents.AI.Workflows;

namespace Part2.AgentFramework.Api.Lessons.L2_28_ExecutorsEdgesEvents.Events;

// Kendi event'iniz: WorkflowEvent'ten türeyen bir sınıf.
internal sealed class InspectionStepEvent(string step, int percent) : WorkflowEvent(step)
{
    public string Step => step;

    public int Percent => percent;
}

// İade edilen ürünü üç adımda inceler. Her adım, gerçek işin yerine kısa bir süre bekler.
internal sealed partial class InspectItem(TimeSpan stepDuration) : Executor("InspectItem")
{
    [MessageHandler]
    private async ValueTask<string> HandleAsync(Order order, IWorkflowContext context, CancellationToken cancellationToken)
    {
        string[] steps = ["Paketi aç", "Hasarı kontrol et", "Parçaları say"];

        for (int i = 0; i < steps.Length; i++)
        {
            await Task.Delay(stepDuration, cancellationToken);

            // Event çağırana gider. Sonraki executor onu görmez.
            await context.AddEventAsync(new InspectionStepEvent(steps[i], (i + 1) * 100 / steps.Length), cancellationToken);
        }

        return $"{order.Product} iyi durumda.";
    }
}
