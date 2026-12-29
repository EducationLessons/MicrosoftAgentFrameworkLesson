// Bir cevabın eksiksizliğini hakem modelle puanlayan yardımcı metodu içerir.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithJudge;

public static class AnswerJudge
{
    // Cevabı ve referansı hakem modele gönderir. Puan 1 ile 5 arasında bir sayıdır.
    public async static Task<NumericMetric> ScoreAsync(ShopQuestion question, string answer, IChatClient judge, CancellationToken cancellationToken)
    {
        var evaluator = new CompletenessEvaluator();

        EvaluationResult result = await evaluator.EvaluateAsync(
            question.Question,
            answer,
            new ChatConfiguration(judge),
            [new CompletenessEvaluatorContext(question.Reference)],
            cancellationToken);

        return result.Get<NumericMetric>(CompletenessEvaluator.CompletenessMetricName);
    }
}
