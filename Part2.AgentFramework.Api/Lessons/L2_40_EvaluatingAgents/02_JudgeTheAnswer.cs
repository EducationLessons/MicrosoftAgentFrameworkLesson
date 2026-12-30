// Aynı çalıştırmaları hem kontrollerle hem de hakem modelle değerlendirir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class JudgeTheAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/judge-the-answer", JudgeAsync);
    }

    private async static Task<JudgeReport> JudgeAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        // İki sayaç: rapor, hakemin maliyetini ayrı gösterir.
        var agentMeter = new UsageMeter(chatClient);
        var judgeMeter = new UsageMeter(chatClient);
        AIAgent agent = OrderAgent.Create(agentMeter, OrderAgent.FirstVersion);

        // Her soru için tek çalıştırma. İki evaluator da aynı çalıştırmaları alır.
        IReadOnlyList<AgentEvaluationResults> results = await agent.EvaluateAsync(
            TestCases.All.Select(test => test.Question),
            [PathChecks.Create(), new ReferenceJudge(judgeMeter)],
            expectedOutput: TestCases.All.Select(test => test.Fact),
            expectedToolCalls: TestCases.All.Select(test => test.ToolCalls),
            cancellationToken: cancellationToken);

        return new JudgeReport(
            [.. CaseReport.CreateAll(results[0]).Zip(results[1].Items, AddScore)],
            agentMeter.Total,
            judgeMeter.Total);
    }

    private static JudgedCase AddScore(CaseReport checks, EvaluationResult judgement)
    {
        NumericMetric score = judgement.Get<NumericMetric>(CompletenessEvaluator.CompletenessMetricName);

        return new JudgedCase(checks, score.Value, CaseReport.IsPassed(score), score.Reason);
    }
}

public record JudgeReport(JudgedCase[] Cases, Usage AgentUsage, Usage JudgeUsage);

public record JudgedCase(CaseReport Checks, double? Score, bool JudgePassed, string? JudgeReason);
