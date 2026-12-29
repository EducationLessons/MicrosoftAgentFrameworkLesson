// Destek kaydını hangi kuyruğa göndereceğine karar veren, test edilebilir kuralları içerir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_DecisionModels;

// Olasılıkları aksiyona çevirir. Yalnızca IDecisionClient'ı bilir, bu yüzden bir test ona istediği cevabı verebilir.
public class TicketRouter(IDecisionClient decisionClient)
{
    private const double MinCategoryProbability = 0.80;
    private const double MinRefundProbability = 0.50;
    private const double MinUrgentScore = 1.50; // 0 = düşük, 1 = orta, 2 = yüksek

    public async Task<TicketRoute> RouteAsync(string ticket, CancellationToken cancellationToken)
    {
        DecisionResponse<TicketDecision> response;
        try
        {
            response = await decisionClient.GetDecisionAsync(
                ticket, TicketDecision.Definition, cancellationToken: cancellationToken);
        }
        catch (DecisionUnansweredException exception)
        {
            return new TicketRoute("Person", false, $"Cevap verilmeyen sorular: {string.Join(", ", exception.QuestionIds)}.", null);
        }

        TicketDecision decision = response.Result;
        double probability = response.GetChoiceDistribution(result => result.Category)[decision.Category];
        bool urgent = decision.Urgency >= MinUrgentScore;

        if (probability < MinCategoryProbability)
        {
            return new TicketRoute("Person", urgent, $"En iyi kategori {decision.Category}, ama model emin değil.", probability);
        }

        return decision.RefundProbability >= MinRefundProbability
            ? new TicketRoute("Refunds", urgent, "Müşteri para iadesi istiyor.", decision.RefundProbability)
            : new TicketRoute(decision.Category.ToString(), urgent, "Kategori net.", probability);
    }
}

// Probability, gerekçenin arkasındaki sayıdır.
public record TicketRoute(string Queue, bool Urgent, string Reason, double? Probability);
