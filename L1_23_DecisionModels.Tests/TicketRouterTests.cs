using Microsoft.Extensions.AI;
using Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;
using Xunit;

namespace L1_23_DecisionModels.Tests;

public class TicketRouterTests
{
    [Fact]
    public async Task ClearTicketGoesToItsQueue()
    {
        TicketRoute route = await RouteAsync(Category(billing: 0.05, technical: 0.05, account: 0.90));

        Assert.Equal("Account", route.Queue);
        // The score is 0 * 0.1 + 1 * 0.2 + 2 * 0.7 = 1.6, and the limit is 1.5.
        Assert.True(route.Urgent);
    }

    [Fact]
    public async Task UnclearTicketGoesToAPerson()
    {
        TicketRoute route = await RouteAsync(Category(billing: 0.25, technical: 0.10, account: 0.65));

        Assert.Equal("Person", route.Queue);
    }

    [Fact]
    public async Task UnansweredQuestionGoesToAPerson()
    {
        TicketRoute route = await RouteAsync(new UnansweredDecisionAnswer("category", DecisionKind.Choice));

        Assert.Equal("Person", route.Queue);
        Assert.Contains("category", route.Reason);
    }

    // Only the category changes from test to test. The other two answers stay the same.
    private static Task<TicketRoute> RouteAsync(DecisionAnswer category)
    {
        var decisionClient = new FakeDecisionClient(
            category,
            new BinaryDecisionAnswer("refundProbability", 0.02),
            new ScoreDecisionAnswer("urgency", null, [new("low", 0.1), new("medium", 0.2), new("high", 0.7)]));

        return new TicketRouter(decisionClient).RouteAsync("The fake client does not read this.", TestContext.Current.CancellationToken);
    }

    private static ChoiceDecisionAnswer Category(double billing, double technical, double account)
    {
        return new ChoiceDecisionAnswer(
            "category", "Account", [new("Billing", billing), new("Technical", technical), new("Account", account)]);
    }
}
