// Plan modu: agent planı ve todo listesini hazırlar, sonra durup onay ister.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class PlanMode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/plan-mode", RunAsync);
    }

    private async static Task<IResult> RunAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var counter = new CountingChatClient(chatClient);
        AIAgent agent = counter.AsHarnessAgent(EventAgent.CreateOptions("plan")).WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        // Agent burada durur ve onay ister. Session sunucuda bekler.
        return Results.Ok(new PlanResult(
            WaitingPlans.Add(session),
            response.Messages[^1].Text,
            await EventAgent.GetTodosAsync(agent, session, cancellationToken),
            counter.Cost));
    }
}

public record PlanResult(Guid PlanId, string Answer, Todo[] Todos, Cost Cost);
