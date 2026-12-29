// Karar bekleyen onay isteklerini session'larıyla birlikte saklar.

using System.Collections.Concurrent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

internal static class PendingApprovals
{
    // Bekleyen her konuşmayı sunucuda tutar. API yeniden başlatılınca silinir.
    private readonly static ConcurrentDictionary<Guid, PendingApproval> Waiting = new();

    // Çalıştırmanın sonucunu bir yanıta çevirir: ya bir cevap ya da bir ID ve karar bekleyen çağrılar.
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

    // Kaydı siler; böylece iki karar aynı anda gelse bile onu yalnızca biri kullanabilir.
    public static PendingApproval? Take(Guid approvalId)
    {
        return Waiting.TryRemove(approvalId, out PendingApproval? pending) ? pending : null;
    }
}

internal sealed record PendingApproval(AgentSession Session, ToolApprovalRequestContent[] Requests);

public record AgentReply(string? Answer, Guid? ApprovalId, WaitingCall[] WaitingCalls, string[] FreeRooms);

public record WaitingCall(string Tool, IDictionary<string, object?>? Arguments);
