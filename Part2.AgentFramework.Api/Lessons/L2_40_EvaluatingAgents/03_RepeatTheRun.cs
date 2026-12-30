// Aynı soruyu birkaç kez çalıştırır: tek bir çalıştırma çok az şey kanıtlar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public static class RepeatTheRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeat-the-run", RepeatAsync);
    }

    private async static Task<IResult> RepeatAsync(int runs, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Her çalıştırma iki ya da üç model çağrısı yapar.
        if (runs is < 1 or > 10)
        {
            return Results.Problem("runs 1 ile 10 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        var meter = new UsageMeter(chatClient);
        AIAgent agent = OrderAgent.Create(meter, OrderAgent.FirstVersion);
        TestCase test = TestCases.CanICancel;

        // Hep aynı soru. Her çalıştırma geçmiş olmadan başlar.
        AgentEvaluationResults results = await agent.EvaluateAsync(
            [test.Question],
            PathChecks.Create(),
            expectedOutput: [test.Fact],
            expectedToolCalls: [test.ToolCalls],
            numRepetitions: runs,
            cancellationToken: cancellationToken);

        CaseReport[] cases = CaseReport.CreateAll(results);

        return Results.Ok(new RepeatReport(
            test.Question,
            cases.Count(report => report.Passed),
            cases.Length,
            [.. cases.Select(report => new RepeatedRun(report.Passed, report.ToolCalls, report.Answer))],
            meter.Total));
    }
}

public record RepeatReport(string Question, int Passed, int Total, RepeatedRun[] Runs, Usage Usage);

public record RepeatedRun(bool Passed, string[] ToolCalls, string Answer);
