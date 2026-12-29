// Bir cevabı, referans cevapla karşılaştırması için hakem modele puanlatır.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;

public static class JudgeScore
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/judge-score", ScoreAsync);
    }

    private async static Task<IResult> ScoreAsync(string answer, [FromKeyedServices(JudgeClient.Key)] IChatClient judge, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return Results.Problem("'answer' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        NumericMetric metric = await AnswerJudge.ScoreAsync(ShopQuestions.Return, answer, judge, cancellationToken);

        // Kütüphanenin kendi kuralı: 4 ya da 5 puan geçer. Puan yoksa başarısız sayılır.
        bool passed = metric.Interpretation is { Failed: false };

        return Results.Ok(new JudgeScoreResponse(metric.Value, passed, metric.Reason));
    }
}

public record JudgeScoreResponse(double? Score, bool Passed, string? Reason);
