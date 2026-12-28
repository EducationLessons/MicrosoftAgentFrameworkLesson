using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class NoDecision
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/no-decision", RunTwiceAsync);
    }

    private static async Task<NoDecisionResponse> RunTwiceAsync(string task, string nextQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = RoomAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        AgentResponse first = await agent.RunAsync(task, session, cancellationToken: cancellationToken);
        int openRequests = first.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>().Count();

        // Nobody decided. The user simply writes something else in the same session.
        AgentResponse second = await agent.RunAsync(nextQuestion, session, cancellationToken: cancellationToken);

        // The framework rejected the open call and told the model so, in place of a tool result.
        string?[] toolResults =
            [.. second.Messages.SelectMany(message => message.Contents).OfType<FunctionResultContent>().Select(result => result.Result?.ToString())];

        return new NoDecisionResponse(openRequests, toolResults, second.Text, RoomAgent.ListFreeRooms());
    }
}

public record NoDecisionResponse(int OpenRequests, string?[] ToolResults, string Answer, string[] FreeRooms);
