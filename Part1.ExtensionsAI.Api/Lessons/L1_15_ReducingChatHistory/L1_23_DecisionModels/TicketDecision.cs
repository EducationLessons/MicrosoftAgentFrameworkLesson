using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

// One property per question.
public record TicketDecision(TicketCategory Category, double RefundProbability, double Urgency)
{
    // Describes the questions, not one call. So we create it once and use it for every ticket.
    public static DecisionDefinition<TicketDecision> Definition { get; } = DecisionDefinition<TicketDecision>.Create(builder =>
    {
        builder.Choice(decision => decision.Category, "What is the customer's main concern?");
        builder.BinaryProbability(decision => decision.RefundProbability, "Is the customer asking for a refund?");
        builder.ExpectedScore(
            decision => decision.Urgency,
            [
                new("low", "Can wait for normal processing."),
                new("medium", "Should be handled today."),
                new("high", "Needs immediate attention.")
            ],
            "How urgent is the ticket?");
    });
}

// The descriptions tell the model what each option means.
public enum TicketCategory
{
    [Description("Payment, invoice, or charge concerns.")]
    Billing,

    [Description("Product defects, errors, or outages.")]
    Technical,

    [Description("Sign-in, profile, or account access.")]
    Account
}
