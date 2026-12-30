// İkinci istek: yöneticinin kararını bekleyen çalıştırmaya gönderir. Bilinmeyen ve ikinci kararları reddeder.

namespace Part2.AgentFramework.Api.Lessons.L2_31_HumanInTheLoopWorkflow;

public static class DecideRefund
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/decide-refund/{refundId}", DecideAsync);
    }

    private async static Task<IResult> DecideAsync(string refundId, ManagerAnswer answer)
    {
        // Bilinmiyor: ID hiç geçerli olmadı ya da API yeniden başlatıldı.
        if (WaitingRefunds.Find(refundId) is not { } refund)
        {
            return Results.Problem("Böyle bir iade bilinmiyor.", statusCode: StatusCodes.Status404NotFound);
        }

        // Geç kalındı: başka biri cevap verdi ya da süre doldu.
        if (!await refund.TryAnswerAsync(answer))
        {
            return Results.Problem($"Bu iade zaten kapandı. {refund.Decision?.Reason}", statusCode: StatusCodes.Status409Conflict);
        }

        return Results.Ok(refund.Decision);
    }
}
