// Aynı workflow nesnesini iki müşteri için çalıştırır: önce arka arkaya, sonra aynı anda.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.InProc;

namespace Part2.AgentFramework.Api.Lessons.L2_29_BuilderAndExecution;

public static class ReuseWorkflow
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/reuse-workflow", CompareAsync);
    }

    // Doğru sonuçlar: 1042 için 45 + 5 = 50 EUR, 1044 için 480 + 40 = 520 EUR.
    private async static Task<ReuseResult[]> CompareAsync()
    {
        return
        [
            await TryAsync("Normal nesne", () => new AddUp()),
            await TryAsync("IResettableExecutor", () => new ResettableAddUp()),
            await TryAsync("Paylaşılabilir diye işaretlenmiş nesne", () => new AddUp(shareable: true)),
            await TryAsync("Factory", RefundTotalWorkflow.AddUpFactory)
        ];
    }

    private async static Task<ReuseResult> TryAsync(string addUp, Func<ExecutorBinding> bindAddUp)
    {
        Workflow workflow = RefundTotalWorkflow.Create(bindAddUp());
        string first = await RunAsync(InProcessExecution.Default, workflow, orderId: 1042);
        string second = await RunAsync(InProcessExecution.Default, workflow, orderId: 1044);

        // Concurrent, aynı workflow'un aynı anda birkaç kez çalışmasına izin verir.
        Workflow parallelWorkflow = RefundTotalWorkflow.Create(bindAddUp());
        string[] atTheSameTime = await Task.WhenAll(
            RunAsync(InProcessExecution.Concurrent, parallelWorkflow, orderId: 1042),
            RunAsync(InProcessExecution.Concurrent, parallelWorkflow, orderId: 1044));

        return new ReuseResult(addUp, [first, second], atTheSameTime);
    }

    private async static Task<string> RunAsync(InProcessExecutionEnvironment environment, Workflow workflow, int orderId)
    {
        try
        {
            await using Run run = await environment.RunAsync(workflow, Shop.FindOrder(orderId)!);

            return $"{orderId}: {run.ReadOutputs<decimal>().Last()} EUR";
        }
        catch (InvalidOperationException exception)
        {
            return $"{orderId}: {exception.Message}";
        }
    }
}

public record ReuseResult(string AddUp, string[] OneAfterAnother, string[] AtTheSameTime);
