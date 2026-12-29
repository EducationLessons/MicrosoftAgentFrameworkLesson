// Aynı cevabı hakeme on kez puanlatarak puanların ne kadar tutarlı olduğunu gösterir.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;

public static class RepeatTheJudge
{
    private const int Runs = 10;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/repeat-the-judge", RepeatAsync);
    }

    private async static Task<RepeatTheJudgeResponse> RepeatAsync(string answer, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        // Aynı cevap aynı hakeme on kez gider.
        NumericMetric[] metrics = await Task.WhenAll(Enumerable.Range(0, Runs)
            .Select(_ => AnswerJudge.ScoreAsync(ShopQuestions.Return, answer, judge, cancellationToken)));

        double?[] scores = [.. metrics.Select(metric => metric.Value)];
        int passed = metrics.Count(metric => metric.Interpretation is { Failed: false });

        return new RepeatTheJudgeResponse(scores, scores.Average(), passed);
    }
}

public record RepeatTheJudgeResponse(double?[] Scores, double? Average, int Passed);
