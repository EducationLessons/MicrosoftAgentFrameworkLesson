// Framework'ün sonuçlarını, API'nin döndürdüğü küçük bir rapora çevirir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

// Bir çalıştırmanın sonucu: agent ne dedi, ne yaptı ve hangi kontroller kaldı.
public record CaseReport(string Question, string Answer, string[] ToolCalls, bool Passed, string?[] Problems)
{
    public static CaseReport[] CreateAll(AgentEvaluationResults results)
    {
        // Items ve InputItems aynı sıradadır.
        return [.. results.InputItems!.Zip(results.Items, Create)];
    }

    // Framework'ten daha katı: sonucu olmayan bir metrik geçmiş sayılmaz.
    public static bool IsPassed(EvaluationMetric metric)
    {
        return metric.Interpretation is { Failed: false };
    }

    private static CaseReport Create(EvalItem item, EvaluationResult result)
    {
        EvaluationMetric[] failed = [.. result.Metrics.Values.Where(metric => !IsPassed(metric))];

        return new CaseReport(
            item.Query,
            item.Response,
            [.. PathChecks.GetToolCalls(item).Select(call => $"{call.Name}({string.Join(", ", call.Arguments?.Values ?? [])})")],
            failed.Length == 0,
            [.. failed.Select(metric => metric.Reason)]);
    }
}
