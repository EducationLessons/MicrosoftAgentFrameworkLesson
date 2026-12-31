// Bekleyen shell komutunu onaylar ya da reddeder ve agent'ı aynı session'da devam ettirir.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Tools.Shell;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class ApproveCommand
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/approve-command", DecideAsync);
    }

    private async static Task<IResult> DecideAsync(
        CommandDecision decision, IChatClient chatClient, LocalShellExecutor shell, CancellationToken cancellationToken)
    {
        // Komut sunucunun belleğinden gelir, asla çağırandan gelmez: onaylanan metin ile çalışan metin aynıdır.
        PendingCommand? pending = PendingCommands.Take(decision.ApprovalId);
        if (pending is null)
        {
            return Results.Problem("Bu onay isteği yok ya da zaten karara bağlandı.", statusCode: StatusCodes.Status404NotFound);
        }

        string? reason = decision.Approved ? null : "Kullanıcı bu komutu reddetti. Yeniden deneme.";
        var message = new ChatMessage(ChatRole.User, [.. pending.Requests.Select(request => request.CreateResponse(decision.Approved, reason))]);

        // Onaylandıysa komut şimdi çalışır ve çıktısı modele gider.
        AgentResponse response = await FileAgent.Create(chatClient, shell)
            .RunAsync(message, pending.Session, cancellationToken: cancellationToken);

        // Agent bir komut daha isteyebilir, bu yüzden cevap öncekiyle aynı biçimdedir.
        return Results.Ok(PendingCommands.CreateReply(response, pending.Session));
    }
}

public record CommandDecision(Guid ApprovalId, bool Approved);
