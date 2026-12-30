// Kapı: her soruyu birkaç kez çalıştırır, sayıları sınırlarla karşılaştırır, geçti ya da kaldı der.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class EvaluationGate
{
    private const int RunsPerQuestion = 5;

    // Toplam, baseline'ın en fazla 15 puan altında olabilir.
    private const double AllowedDrop = 0.15;

    // Normal bir değerlendirme yaklaşık 35 model çağrısı yapar. Kötüleşen bir agent çok daha fazlasını yapabilir.
    private const int MaxModelCalls = 80;

    public async static Task<GateReport> RunAsync(IChatClient chatClient, string bookingRule, CancellationToken cancellationToken)
    {
        var budget = new ModelCallBudget(chatClient, MaxModelCalls);
        GateQuestion[] questions = GateQuestions.All;

        AgentEvaluationResults results = await BookingAgent.Create(budget, bookingRule).EvaluateAsync(
            questions.Select(question => question.Text),
            GateQuestions.CreateChecks(),
            expectedOutput: questions.Select(question => question.Fact),
            expectedToolCalls: questions.Select(question => new[] { question.ToolCall }),
            numRepetitions: RunsPerQuestion,
            cancellationToken: cancellationToken);

        return Decide([.. questions.Select(question => CountRuns(question, results))], ReadBaseline(), budget.Usage);
    }

    // Yalnızca sayı alır; bu yüzden unit testler bu kararı model olmadan kontrol edebilir.
    public static GateReport Decide(QuestionResult[] questions, Baseline baseline, ModelUsage usage)
    {
        int passed = questions.Sum(question => question.Passed);
        int total = questions.Sum(question => question.Total);
        double lowestRate = baseline.PassRate - AllowedDrop;

        List<string> reasons = [.. questions
            .Where(question => question.PassRate < question.MinimumPassRate)
            .Select(question => $"'{question.Question}': {question.Total} çalıştırmanın {question.Passed} tanesi geçti. En az yüzde {question.MinimumPassRate * 100:0} gerekir.")];

        if ((double)passed / total < lowestRate)
        {
            reasons.Add($"Bütün sorularda {total} çalıştırmanın {passed} tanesi geçti. Baseline en az yüzde {lowestRate * 100:0} ister.");
        }

        return new GateReport(reasons.Count == 0, reasons, passed, total, baseline, questions, usage);
    }

    // Burada results.AllPassed kullanmayın: 1.29.0 sürümünde hatayla biten bir kontrolü de geçmiş sayar.
    public static bool IsPassed(EvaluationResult run)
    {
        return run.Metrics.Count > 0 && run.Metrics.Values.All(metric => metric.Interpretation is { Failed: false });
    }

    private static QuestionResult CountRuns(GateQuestion question, AgentEvaluationResults results)
    {
        // InputItems ve Items aynı sıradadır.
        EvaluationResult[] runs = [.. results.InputItems!
            .Zip(results.Items)
            .Where(pair => pair.First.Query == question.Text)
            .Select(pair => pair.Second)];

        string[] problems = [.. runs
            .SelectMany(run => run.Metrics.Values)
            .Where(metric => metric.Interpretation is not { Failed: false })
            .Select(metric => metric.Reason ?? $"{metric.Name} sonuç vermedi.")
            .Distinct()];

        return new QuestionResult(question.Text, runs.Count(IsPassed), runs.Length, question.MinimumPassRate, problems);
    }

    private static Baseline ReadBaseline()
    {
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Lessons", "L3_13_CiCdEvaluationGates", "baseline.json"));

        return JsonSerializer.Deserialize<Baseline>(json, JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException("baseline.json boş.");
    }
}

public record GateReport(
    bool Passed, IReadOnlyList<string> Reasons, int PassedRuns, int TotalRuns, Baseline Baseline, QuestionResult[] Questions, ModelUsage Usage);

public record QuestionResult(string Question, int Passed, int Total, double MinimumPassRate, string[] Problems)
{
    public double PassRate => (double)Passed / Total;
}

public record Baseline(int PassedRuns, int TotalRuns)
{
    public double PassRate => (double)PassedRuns / TotalRuns;
}
