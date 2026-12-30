// Her cevabı referans cevapla karşılaştırması için hakem modele puanlatır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.AI.Evaluation;
using Microsoft.Extensions.AI.Evaluation.Quality;

namespace Part2.AgentFramework.Api.Lessons.L2_40_EvaluatingAgents;

public sealed class ReferenceJudge(IChatClient chatClient) : IAgentEvaluator
{
    // Cevapları yazan model değil.
    private const string Model = "mistralai/mistral-5-flash";

    private readonly ChatConfiguration _configuration = new(chatClient.AsBuilder()
        .ConfigureOptions(options =>
        {
            options.ModelId = Model;

            // Evaluator yalnızca 800'e izin verir. Gizli reasoning, puan yazılmadan önce bunu tüketebilir.
            options.MaxOutputTokens = 4000;
        })
        .Build());

    public string Name => nameof(ReferenceJudge);

    public async Task<AgentEvaluationResults> EvaluateAsync(
        IReadOnlyList<EvalItem> items, string evalName = "Reference Judge", CancellationToken cancellationToken = default)
    {
        var evaluator = new CompletenessEvaluator();
        var results = new List<EvaluationResult>();

        foreach (EvalItem item in items)
        {
            TestCase test = TestCases.All.Single(test => test.Question == item.Query);

            results.Add(await evaluator.EvaluateAsync(
                item.Query,
                item.Response,
                _configuration,
                [new CompletenessEvaluatorContext(test.Reference)],
                cancellationToken));
        }

        return new AgentEvaluationResults(Name, results, items);
    }
}
