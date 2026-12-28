using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_EvaluatingResponses;

public static class AnswerJudge
{
    // Sends the answer and the reference to the judge model. The score is a number from 1 to 5.
    public static async Task<NumericMetric> ScoreAsync(ShopQuestion question, string answer, IChatClient judge, CancellationToken cancellationToken)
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
