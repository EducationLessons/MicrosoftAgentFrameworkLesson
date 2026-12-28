namespace Part1.ExtensionsAI.Api.Lessons.L1_23_DecisionModels;

public static class RouteTicket
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/route-ticket", RouteAsync);
    }

    private static Task<TicketRoute> RouteAsync(string ticket, TicketRouter router, CancellationToken cancellationToken)
    {
        // The rules are in TicketRouter, so that a test can use them without this endpoint and without a model.
        return router.RouteAsync(ticket, cancellationToken);
    }
}
