// Onay bekleyen shell komutlarını session'larıyla birlikte saklar ve çalıştırmanın sonucunu yanıta çevirir.

using System.Collections.Concurrent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

internal static class PendingCommands
{
    // Bekleyen her konuşmayı sunucuda tutar. API yeniden başlatılınca silinir.
    private readonly static ConcurrentDictionary<Guid, PendingCommand> Waiting = new();

    public static ShellReply CreateReply(AgentResponse response, AgentSession session)
    {
        AIContent[] contents = [.. response.Messages.SelectMany(message => message.Contents)];
        ToolApprovalRequestContent[] requests = [.. contents.OfType<ToolApprovalRequestContent>()];

        // Bu çalıştırmada gerçekten çalışan komutlar ve modelin gördüğü çıktılar.
        RanCommand[] ran =
        [
            .. contents.OfType<FunctionResultContent>().Select(result => new RanCommand(
                ReadCommand(contents.OfType<FunctionCallContent>().FirstOrDefault(call => call.CallId == result.CallId)), $"{result.Result}"))
        ];

        if (requests.Length == 0)
        {
            return new ShellReply(response.Text, null, [], ran);
        }

        var approvalId = Guid.NewGuid();
        Waiting[approvalId] = new PendingCommand(session, requests);

        // Onaylayan kişi tam olarak bu metni görür: shell bunu çalıştıracak.
        string[] commands = [.. requests.Select(request => ReadCommand(request.ToolCall as FunctionCallContent))];

        return new ShellReply(null, approvalId, commands, ran);
    }

    // Kaydı siler; böylece bir komut yalnızca bir kez karara bağlanır.
    public static PendingCommand? Take(Guid approvalId)
    {
        return Waiting.TryRemove(approvalId, out PendingCommand? pending) ? pending : null;
    }

    private static string ReadCommand(FunctionCallContent? call)
    {
        return call?.Arguments is not null && call.Arguments.TryGetValue("command", out object? command) ? $"{command}" : "";
    }
}

internal sealed record PendingCommand(AgentSession Session, ToolApprovalRequestContent[] Requests);

public record ShellReply(string? Answer, Guid? ApprovalId, string[] WaitingCommands, RanCommand[] Ran);

public record RanCommand(string Command, string Output);
