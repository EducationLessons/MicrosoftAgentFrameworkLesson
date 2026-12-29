// Kategori, iade ve aciliyet sorularını tek istekte sorar ve cevapları tek bir C# nesnesinde toplar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_DecisionModels;

public static class SeveralQuestions
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/several-questions", AskAsync);
    }

    private async static Task<SeveralQuestionsResponse> AskAsync(
        string ticket, IDecisionClient decisionClient, CancellationToken cancellationToken)
    {
        // Üç sorunun hepsini tek istekte gönderir ve cevaplarla bir TicketDecision doldurur.
        DecisionResponse<TicketDecision> response = await decisionClient.GetDecisionAsync(
            ticket, TicketDecision.Definition, cancellationToken: cancellationToken);

        TicketDecision decision = response.Result;

        // Result yalnızca en iyi kategoriyi tutar. Bu ise her kategorinin olasılığını verir.
        IReadOnlyDictionary<TicketCategory, double> categories = response.GetChoiceDistribution(result => result.Category);

        return new SeveralQuestionsResponse(
            decision.Category.ToString(),
            categories.ToDictionary(category => category.Key.ToString(), category => category.Value),
            decision.RefundProbability,
            Math.Round(decision.Urgency, 2),
            response.Usage?.InputTokenCount);
    }
}

public record SeveralQuestionsResponse(
    string Category, Dictionary<string, double> Categories, double RefundProbability, double Urgency, long? InputTokens);
