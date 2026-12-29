// Bir destek kaydını, modelin olasılıklarına göre doğru kuyruğa yönlendirir.

namespace Part1.ExtensionsAI.Api.Lessons.L1_22_DecisionModels;

public static class RouteTicket
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/route-ticket", RouteAsync);
    }

    private static Task<TicketRoute> RouteAsync(string ticket, TicketRouter router, CancellationToken cancellationToken)
    {
        // Kurallar TicketRouter içindedir; böylece bir test onları bu endpoint ve model olmadan kullanabilir.
        return router.RouteAsync(ticket, cancellationToken);
    }
}
