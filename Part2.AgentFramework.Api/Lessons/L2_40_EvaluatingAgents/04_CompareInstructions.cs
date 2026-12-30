// Talimatların iki sürümünü aynı sorularla ve birkaç tekrarla karşılaştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class CompareInstructions
{
    private const int RunsPerQuestion = 4;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/compare-instructions", CompareAsync);
    }

    private async static Task<ComparisonReport> CompareAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Yalnızca talimatlar farklıdır. Sorular, tool'lar, model ve kontroller aynı kalır.
        VersionReport[] versions = await Task.WhenAll(
            TestVersionAsync(OrderAgent.FirstVersion, chatClient, cancellationToken),
            TestVersionAsync(OrderAgent.SecondVersion, chatClient, cancellationToken));

        return new ComparisonReport(versions[0], versions[1]);
    }

    private async static Task<VersionReport> TestVersionAsync(string instructions, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var meter = new UsageMeter(chatClient);
        AIAgent agent = OrderAgent.Create(meter, instructions);

        AgentEvaluationResults results = await agent.EvaluateAsync(
            TestCases.All.Select(test => test.Question),
            PathChecks.Create(),
            expectedOutput: TestCases.All.Select(test => test.Fact),
            expectedToolCalls: TestCases.All.Select(test => test.ToolCalls),
            numRepetitions: RunsPerQuestion,
            cancellationToken: cancellationToken);

        QuestionReport[] questions = [.. CaseReport.CreateAll(results)
            .GroupBy(report => report.Question)
            .Select(runs => new QuestionReport(
                runs.Key,
                runs.Count(run => run.Passed),
                runs.Count(),
                [.. runs.SelectMany(run => run.Problems).Distinct()]))];

        return new VersionReport(questions.Sum(question => question.Passed), questions.Sum(question => question.Total), questions, meter.Total);
    }
}

public record ComparisonReport(VersionReport FirstVersion, VersionReport SecondVersion);

public record VersionReport(int Passed, int Total, QuestionReport[] Questions, Usage Usage);

public record QuestionReport(string Question, int Passed, int Total, string?[] Problems);
