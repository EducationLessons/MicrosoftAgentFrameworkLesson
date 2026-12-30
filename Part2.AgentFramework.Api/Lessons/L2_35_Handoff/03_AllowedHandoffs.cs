// Hangi agent'ın kime devredebileceğini kod belirler. İzin yoksa agent devredemez.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

public static class AllowedHandoffs
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/allowed-handoffs", AskAsync);
    }

    private async static Task<IResult> AskAsync(string message, bool ordersToRefunds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var team = new SupportTeam(chatClient);

        HandoffWorkflowBuilder builder = AgentWorkflowBuilder.CreateHandoffBuilderWith(team.Triage)
            .WithHandoffs(team.Triage, [team.Orders, team.Refunds]);

        if (ordersToRefunds)
        {
            // Üçüncü argüman, modele bu devri ne zaman kullanacağını söyler.
            builder.WithHandoff(team.Orders, team.Refunds, "Müşteri ayrıca iade istiyor.");
        }

        AIAgent supportDesk = builder.Build().AsAIAgent(name: "SupportDesk");
        AgentResponse response = await supportDesk.RunAsync(message, cancellationToken: cancellationToken);

        return AgentStep.HasError(response)
            ? Results.Problem("Destek masası cevap veremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(AgentStep.From(response));
    }
}
