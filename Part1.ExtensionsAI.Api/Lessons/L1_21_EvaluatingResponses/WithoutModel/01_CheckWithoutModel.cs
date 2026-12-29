// Bir cevabı model kullanmadan, içermesi gereken bilgiye ve kelime sayısına göre değerlendirir.

using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithoutModel;

public static class CheckWithoutModel
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-without-model", CheckAsync);
    }

    private async static Task<CheckWithoutModelResponse> CheckAsync(string answer, CancellationToken cancellationToken)
    {
        var evaluator = new FactEvaluator(ShopQuestions.Return.Fact, maxWords: 40);

        EvaluationResult result = await evaluator.EvaluateAsync(answer, cancellationToken: cancellationToken);

        bool? containsFact = result.Get<BooleanMetric>(FactEvaluator.ContainsFact).Value;
        double? words = result.Get<NumericMetric>(FactEvaluator.WordCount).Value;
        bool passed = result.Metrics.Values.All(metric => metric.Interpretation is { Failed: false });

        return new CheckWithoutModelResponse(passed, containsFact, words);
    }
}

public record CheckWithoutModelResponse(bool Passed, bool? ContainsFact, double? Words);
