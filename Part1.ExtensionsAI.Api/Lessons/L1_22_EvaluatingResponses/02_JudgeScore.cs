using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class JudgeScore
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/judge-score", ScoreAsync);
    }

    private static async Task<IResult> ScoreAsync(string answer, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return Results.Problem("The 'answer' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        NumericMetric metric = await AnswerJudge.ScoreAsync(ShopQuestions.Return, answer, judge, cancellationToken);

        // The library's own rule: a score of 4 or 5 passes. No score is a failure.
        bool passed = metric.Interpretation is { Failed: false };

        return Results.Ok(new JudgeScoreResponse(metric.Value, passed, metric.Reason));
    }
}

public record JudgeScoreResponse(double? Score, bool Passed, string? Reason);
