// Execute modu: onaylanan planı aynı session'da sonuna kadar uygular.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class ExecuteMode
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/execute-mode", RunAsync);
    }

    private async static Task<IResult> RunAsync(Guid planId, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (WaitingPlans.Take(planId) is not { } session)
        {
            return Results.Problem("Bu plan yok ya da biri onu zaten başlattı.", statusCode: StatusCodes.Status404NotFound);
        }

        var counter = new CountingChatClient(chatClient);
        AIAgent agent = counter.AsHarnessAgent(EventAgent.CreateOptions("plan")).WithTelemetry();

        // Bu endpoint'i çağırmak onay demektir. Modu model değil, kodunuz değiştirir.
        await agent.GetService<AgentModeProvider>()!.SetModeAsync(session, "execute", cancellationToken);

        AgentResponse response = await agent.RunAsync("Planı onaylıyorum.", session, cancellationToken: cancellationToken);

        return Results.Ok(new ExecuteResult(
            response.Messages[^1].Text,
            await EventAgent.GetTodosAsync(agent, session, cancellationToken),
            counter.Cost));
    }
}

public record ExecuteResult(string Answer, Todo[] Todos, Cost Cost);
