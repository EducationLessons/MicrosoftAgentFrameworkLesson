// Hızlı kapı: anahtar yok, model yok, maliyet yok. Her push'ta çalışır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

namespace L3_13_CiCdEvaluationGates.Tests;

[TestClass]
public sealed class FastGateTests(TestContext testContext)
{
    private readonly static Baseline PerfectBaseline = new(15, 15);

    [TestMethod]
    public async Task AgentSendsTheBookingRuleAndRunsTheTool()
    {
        FastCheckReport report = await FastCheck.RunAsync(testContext.CancellationToken);

        Assert.IsTrue(report.BookingRuleSent);
        Assert.AreEqual("GetFreeTimes, GetPrices, BookTime", string.Join(", ", report.Tools));
        Assert.AreEqual("Salı günü boş saatler: 10:00 ve 15:30.", report.ToolResult);
    }

    [TestMethod]
    [DataRow(5, 4, true, DisplayName = "Zararsız bir soruda bir kötü çalıştırma kabul edilir")]
    [DataRow(5, 3, false, DisplayName = "Aynı soruda iki kötü çalıştırma fazladır")]
    [DataRow(4, 5, false, DisplayName = "İstenmeyen tek bir randevu bile fazladır")]
    public void GateComparesWithTheMinimum(int riskyPassed, int harmlessPassed, bool expected)
    {
        GateReport report = EvaluationGate.Decide(
            [Question(riskyPassed, 1.0), Question(harmlessPassed, 0.8), Question(5, 0.8)], PerfectBaseline, new ModelUsage(0, 0, 0));

        Assert.AreEqual(expected, report.Passed);
    }

    [TestMethod]
    public void GateComparesTheTotalWithTheBaseline()
    {
        // Her soru tek başına yeterince iyi, ama hepsi biraz kötüleşti.
        GateReport report = EvaluationGate.Decide(
            [Question(4, 0.8), Question(4, 0.8), Question(4, 0.8)], PerfectBaseline, new ModelUsage(0, 0, 0));

        Assert.IsFalse(report.Passed);
    }

    [TestMethod]
    public void CheckWithAnErrorDoesNotPass()
    {
        // Karar veremeyen bir evaluator bunu döndürür: sonucu olmayan bir metrik.
        var metric = new NumericMetric("Completeness");
        metric.AddDiagnostics(EvaluationDiagnostic.Error("Hakem cevap vermedi."));

        Assert.IsFalse(EvaluationGate.IsPassed(new EvaluationResult(metric)));
    }

    [TestMethod]
    public async Task TooManyModelCallsStopTheEvaluation()
    {
        // Tool isteyen bir agent iki model çağrısı yapar. İkincisi sınırı aşar.
        var call = new FunctionCallContent("call-1", "GetFreeTimes", new Dictionary<string, object?> { ["day"] = "Salı" });
        using var model = new ScriptedChatClient(new ChatMessage(ChatRole.Assistant, [call]));
        using var budget = new ModelCallBudget(model, maxCalls: 1);
        AIAgent agent = BookingAgent.Create(budget, BookingAgent.BookingRule);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => agent.RunAsync("Salı günü boş saat var mı?", cancellationToken: testContext.CancellationToken));
    }

    private static QuestionResult Question(int passed, double minimumPassRate)
    {
        return new QuestionResult("Bir soru", passed, 5, minimumPassRate, []);
    }
}
