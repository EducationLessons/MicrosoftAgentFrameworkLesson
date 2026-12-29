// Agent'a bir görev verir; agent onay gerektiren bir tool isterse çalıştırmayı durdurup karar bekler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class AskTheAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/ask-the-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = RoomAgent.Create(chatClient);

        // Session, konuşmayı ve bekleyen onay isteklerini tutar.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(task, session, cancellationToken: cancellationToken);

        // BookRoom henüz çalışmadı. Model onu istediğinde yanıtta cevap yerine bir istek bulunur.
        return Results.Ok(PendingApprovals.CreateReply(response, session));
    }
}
