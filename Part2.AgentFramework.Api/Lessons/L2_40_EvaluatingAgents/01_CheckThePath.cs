// Her soruyu bir kez çalıştırır; hem cevabı hem de agent'ın izlediği yolu kontrol eder.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class CheckThePath
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-the-path", CheckAsync);
    }

    private async static Task<PathReport> CheckAsync(IChatClient chatClient, CancellationToken cancellationToken)
    {
        var meter = new UsageMeter(chatClient);
        AIAgent agent = OrderAgent.Create(meter, OrderAgent.FirstVersion);

        // Agent'ı her soru için bir kez çalıştırır, sonra her çalıştırmaya bütün kontrolleri uygular.
        AgentEvaluationResults results = await agent.EvaluateAsync(
            TestCases.All.Select(test => test.Question),
            PathChecks.Create(),
            expectedOutput: TestCases.All.Select(test => test.Fact),
            expectedToolCalls: TestCases.All.Select(test => test.ToolCalls),
            cancellationToken: cancellationToken);

        CaseReport[] cases = CaseReport.CreateAll(results);

        return new PathReport(cases.Count(report => report.Passed), cases.Length, cases, meter.Total);
    }
}

public record PathReport(int Passed, int Total, CaseReport[] Cases, Usage Usage);
