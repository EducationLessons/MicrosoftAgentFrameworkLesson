// İlk devir: Triage konuşmayı iki uzmandan birine verir ve müşteriye uzman cevap yazar.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

public static class FirstHandoff
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/first-handoff", AskAsync);
    }

    private async static Task<IResult> AskAsync(string message, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var team = new SupportTeam(chatClient);

        // Mesajı önce Triage alır. İki uzmandan birine devredebilir.
        AIAgent supportDesk = AgentWorkflowBuilder.CreateHandoffBuilderWith(team.Triage)
            .WithHandoffs(team.Triage, [team.Orders, team.Refunds])
            .Build()
            .AsAIAgent(name: "SupportDesk");

        AgentResponse response = await supportDesk.RunAsync(message, cancellationToken: cancellationToken);

        return AgentStep.HasError(response)
            ? Results.Problem("Destek masası cevap veremedi.", statusCode: StatusCodes.Status502BadGateway)
            : Results.Ok(AgentStep.From(response));
    }
}
