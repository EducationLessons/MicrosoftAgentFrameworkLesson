using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class AskTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/ask-the-agent", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("The 'task' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = RoomAgent.Create(chatClient);

        // The session holds the conversation and the open approval requests.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        // BookRoom has not run yet. When the model asks for it, the response holds a request instead of an answer.
        return Results.Ok(PendingApprovals.CreateReply(response, session));
    }
}
