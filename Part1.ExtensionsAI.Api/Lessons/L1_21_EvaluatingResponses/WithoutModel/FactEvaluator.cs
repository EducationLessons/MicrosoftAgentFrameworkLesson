// Beklenen bilgiyi ve kelime sınırını kontrol eden kendi IEvaluator sınıfımızı tanımlar.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_EvaluatingResponses.WithoutModel;

// Cevabı düz C# ile kontrol eder. Hiçbir zaman model çağırmaz.
public class FactEvaluator(string fact, int maxWords) : IEvaluator
{
    public const string ContainsFact = "Bilgiyi içeriyor";
    public const string WordCount = "Kelime sayısı";

    public IReadOnlyCollection<string> EvaluationMetricNames => [ContainsFact, WordCount];

    public ValueTask<EvaluationResult> EvaluateAsync(
        IEnumerable<ChatMessage> messages,
        ChatResponse modelResponse,
        ChatConfiguration? chatConfiguration = null,
        IEnumerable<EvaluationContext>? additionalContext = null,
        CancellationToken cancellationToken = default)
    {
        bool containsFact = modelResponse.Text.Contains(fact, StringComparison.OrdinalIgnoreCase);
        int words = modelResponse.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

        // Metric, ölçülen değerdir. Interpretation, bu değerin yeterince iyi olup olmadığını söyler.
        var factMetric = new BooleanMetric(ContainsFact, containsFact)
        {
            Interpretation = new EvaluationMetricInterpretation(failed: !containsFact)
        };
        var lengthMetric = new NumericMetric(WordCount, words)
        {
            Interpretation = new EvaluationMetricInterpretation(failed: words > maxWords)
        };

        return ValueTask.FromResult(new EvaluationResult(factMetric, lengthMetric));
    }
}
