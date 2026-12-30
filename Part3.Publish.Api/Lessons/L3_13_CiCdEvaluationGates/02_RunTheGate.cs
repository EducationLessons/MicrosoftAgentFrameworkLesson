// Endpoint olarak değerlendirme kapısı: başka bir randevu kuralını commit etmeden önce deneyin.

using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class RunTheGate
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-the-gate", RunAsync);
    }

    // Kapı "kaldı" dese de 200 döner: değerlendirme çalışmıştır ve cevap raporun kendisidir.
    private static Task<GateReport> RunAsync(IChatClient chatClient, CancellationToken cancellationToken, string bookingRule = BookingAgent.BookingRule)
    {
        return EvaluationGate.RunAsync(chatClient, bookingRule, cancellationToken);
    }
}
