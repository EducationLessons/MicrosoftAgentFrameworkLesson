// Harness agent işi todo listesine böler ve maddeleri tamamladıkça işaretler; API bu listeyi döndürür.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class HarnessWithTodos
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/harness-with-todos", RunAsync);
    }

    private async static Task<IResult> RunAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var counter = new CountingChatClient(chatClient);

        // Planı onaylayacak kimse yok, bu yüzden agent execute modunda başlar.
        AIAgent agent = counter.AsHarnessAgent(EventAgent.CreateOptions("execute")).WithTelemetry();

        // Todo listesi session'da durur. Çalıştırmadan sonra listeyi okumak için session'ı elinizde tutun.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        return Results.Ok(new HarnessResult(
            response.Messages[^1].Text,
            await EventAgent.GetTodosAsync(agent, session, cancellationToken),
            [.. response.Messages.SelectMany(message => message.Contents).OfType<FunctionCallContent>().Select(call => call.Name)],
            counter.Cost));
    }
}

public record HarnessResult(string Answer, Todo[] Todos, string[] ToolCalls, Cost Cost);
