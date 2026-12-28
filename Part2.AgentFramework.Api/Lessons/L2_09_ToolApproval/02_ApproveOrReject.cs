using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class ApproveOrReject
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/approve-or-reject", DecideAsync);
    }

    private static async Task<IResult> DecideAsync(
        Decision decision, [FromHeader(Name = "X-Api-Key")] string? apiKey, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // 1. The server decides who may approve.
        DemoUser? user = DemoUsers.Find(apiKey);
        if (user is null)
        {
            return Results.Problem("Unknown user.", statusCode: StatusCodes.Status401Unauthorized);
        }

        if (!user.CanApprove)
        {
            return Results.Problem($"{user.Name} may not approve tool calls.", statusCode: StatusCodes.Status403Forbidden);
        }

        // 2. The tool call comes from the server's memory, never from the caller.
        PendingApproval? pending = PendingApprovals.Take(decision.ApprovalId);
        if (pending is null)
        {
            return Results.Problem("This approval does not exist or is already decided.", statusCode: StatusCodes.Status404NotFound);
        }

        // 3. Answer every request with the same decision and continue in the same session.
        string? reason = decision.Approved ? null : $"{user.Name} rejected this call. Do not try it again.";
        var message = new ChatMessage(ChatRole.User, [.. pending.Requests.Select(request => request.CreateResponse(decision.Approved, reason))]);

        AgentResponse response = await RoomAgent.Create(chatClient)
            .RunAsync(message, pending.Session, cancellationToken: cancellationToken);

        // The agent may ask for another approval, so the reply has the same form as before.
        return Results.Ok(PendingApprovals.CreateReply(response, pending.Session));
    }
}

public record Decision(Guid ApprovalId, bool Approved);
