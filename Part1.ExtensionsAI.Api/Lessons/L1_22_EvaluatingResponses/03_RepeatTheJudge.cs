using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class RepeatTheJudge
{
    private const int Runs = 10;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeat-the-judge", RepeatAsync);
    }

    private static async Task<RepeatTheJudgeResponse> RepeatAsync(string answer, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        // The same answer goes to the same judge ten times.
        NumericMetric[] metrics = await Task.WhenAll(Enumerable.Range(0, Runs)
            .Select(_ => AnswerJudge.ScoreAsync(ShopQuestions.Return, answer, judge, cancellationToken)));

        double?[] scores = [.. metrics.Select(metric => metric.Value)];
        int passed = metrics.Count(metric => metric.Interpretation is { Failed: false });

        return new RepeatTheJudgeResponse(scores, scores.Average(), passed);
    }
}

public record RepeatTheJudgeResponse(double?[] Scores, double? Average, int Passed);
