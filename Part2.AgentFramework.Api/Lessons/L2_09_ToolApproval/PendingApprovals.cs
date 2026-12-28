using System.Collections.Concurrent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

internal static class PendingApprovals
{
    // Keeps each waiting conversation on the server. A restart of the API clears it.
    private static readonly ConcurrentDictionary<Guid, PendingApproval> Waiting = new();

    // Turns the result of a run into a reply: an answer, or an ID and the calls that wait for a decision.
    public static AgentReply CreateReply(AgentResponse response, AgentSession session)
    {
        ToolApprovalRequestContent[] requests =
            [.. response.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>()];

        if (requests.Length == 0)
        {
            return new AgentReply(response.Text, null, [], RoomAgent.ListFreeRooms());
        }

        var approvalId = Guid.NewGuid();
        Waiting[approvalId] = new PendingApproval(session, requests);

        WaitingCall[] calls =
            [.. requests.Select(request => request.ToolCall).OfType<FunctionCallContent>().Select(call => new WaitingCall(call.Name, call.Arguments))];

        return new AgentReply(null, approvalId, calls, RoomAgent.ListFreeRooms());
    }

    // Removes the entry, so only one decision can use it, even when two arrive together.
    public static PendingApproval? Take(Guid approvalId)
    {
        return Waiting.TryRemove(approvalId, out PendingApproval? pending) ? pending : null;
    }
}

internal sealed record PendingApproval(AgentSession Session, ToolApprovalRequestContent[] Requests);

public record AgentReply(string? Answer, Guid? ApprovalId, WaitingCall[] WaitingCalls, string[] FreeRooms);

public record WaitingCall(string Tool, IDictionary<string, object?>? Arguments);
