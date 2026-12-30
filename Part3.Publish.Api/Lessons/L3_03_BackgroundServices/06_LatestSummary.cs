// Zamanlayıcının yazdığı son özeti okur.

using Microsoft.EntityFrameworkCore;

namespace Part3.Publish.Api.Lessons.L3_03_BackgroundServices;

public static class LatestSummary
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/latest-summary", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(JobsContext database, CancellationToken cancellationToken)
    {
        ComplaintSummary? summary = await database.Summaries
            .OrderByDescending(summary => summary.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return summary is null
            ? Results.Problem("Henüz özet yok.", statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(summary);
    }
}
