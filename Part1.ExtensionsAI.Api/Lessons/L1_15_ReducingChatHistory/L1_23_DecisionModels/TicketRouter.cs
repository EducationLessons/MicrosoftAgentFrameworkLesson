using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

// Turns probabilities into an action. It knows only IDecisionClient, so a test can give it any answer.
public class TicketRouter(IDecisionClient decisionClient)
{
    private const double MinCategoryProbability = 0.80;
    private const double MinRefundProbability = 0.50;
    private const double MinUrgentScore = 1.50; // 0 = low, 1 = medium, 2 = high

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
            return new TicketRoute("Person", false, $"No answer for: {string.Join(", ", exception.QuestionIds)}.", null);
        }

        TicketDecision decision = response.Result;
        double probability = response.GetChoiceDistribution(result => result.Category)[decision.Category];
        bool urgent = decision.Urgency >= MinUrgentScore;

        if (probability < MinCategoryProbability)
        {
            return new TicketRoute("Person", urgent, $"{decision.Category} is the best category, but the model is not sure.", probability);
        }

        return decision.RefundProbability >= MinRefundProbability
            ? new TicketRoute("Refunds", urgent, "The customer asks for a refund.", decision.RefundProbability)
            : new TicketRoute(decision.Category.ToString(), urgent, "The category is clear.", probability);
    }
}

// Probability is the number behind the reason.
public record TicketRoute(string Queue, bool Urgent, string Reason, double? Probability);
