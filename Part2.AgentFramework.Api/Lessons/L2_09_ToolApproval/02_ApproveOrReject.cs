// Yetkili bir kişinin bekleyen tool çağrısını onaylamasını ya da reddetmesini sağlar ve agent'ı devam ettirir.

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

    private async static Task<IResult> DecideAsync(
        Decision decision, [FromHeader(Name = "X-Api-Key")] string? apiKey, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // 1. Kimin onaylayabileceğine sunucu karar verir.
        DemoUser? user = DemoUsers.Find(apiKey);
        if (user is null)
        {
            return Results.Problem("Bilinmeyen kullanıcı.", statusCode: StatusCodes.Status401Unauthorized);
        }

        if (!user.CanApprove)
        {
            return Results.Problem($"{user.Name} tool çağrılarını onaylayamaz.", statusCode: StatusCodes.Status403Forbidden);
        }

        // 2. Tool çağrısı sunucunun belleğinden gelir, asla çağırandan gelmez.
        PendingApproval? pending = PendingApprovals.Take(decision.ApprovalId);
        if (pending is null)
        {
            return Results.Problem("Bu onay isteği yok ya da zaten karara bağlandı.", statusCode: StatusCodes.Status404NotFound);
        }

        // 3. Her isteğe aynı kararla cevap ver ve aynı session'da devam et.
        string? reason = decision.Approved ? null : $"{user.Name} bu çağrıyı reddetti. Yeniden deneme.";
        var message = new ChatMessage(ChatRole.User, [.. pending.Requests.Select(request => request.CreateResponse(decision.Approved, reason))]);

        AgentResponse response = await RoomAgent.Create(chatClient)
            .RunAsync(message, pending.Session, cancellationToken: cancellationToken);

        // Agent başka bir onay isteyebilir, bu yüzden cevap öncekiyle aynı biçimdedir.
        return Results.Ok(PendingApprovals.CreateReply(response, pending.Session));
    }
}

public record Decision(Guid ApprovalId, bool Approved);
