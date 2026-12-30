// Bir adım iki kez çalışabilir: rezervasyonu gönderir, bağlantı kopar ve scheduler adımı yeniden başlatır.

using System.Collections.Concurrent;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class SendBooking
{
    public const string OrchestrationName = "SendBooking";
    public const string ActivityName = "SendToTravelOffice";

    // Seyahat ofisinin sisteminin yerini tutar. Anahtarını zaten bildiği bir rezervasyonu yok sayar.
    private readonly static ConcurrentDictionary<string, string> TravelOffice = new();

    // Yalnızca ders için: her rezervasyonun ilk denemesini başarısız yapar.
    private readonly static ConcurrentDictionary<string, bool> FailedOnce = new();

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/send-booking", SendAsync);
    }

    private async static Task<IResult> SendAsync(DurableTaskClient client, CancellationToken cancellationToken, bool useKey = true)
    {
        string id = await client.ScheduleNewOrchestrationInstanceAsync(OrchestrationName, useKey, cancellationToken);
        await client.WaitForInstanceCompletionAsync(id, cancellationToken);

        return Results.Ok(new BookingReport(useKey, TravelOffice.Values.Count(booking => booking == id)));
    }

    public async static Task RunAsync(TaskOrchestrationContext context, bool useKey)
    {
        // Adım en fazla üç kez çalışabilir, denemeler arasında bir saniye vardır.
        TaskOptions options = TaskOptions.FromRetryPolicy(new RetryPolicy(maxNumberOfAttempts: 3, firstRetryInterval: TimeSpan.FromSeconds(1)));

        // Anahtar burada oluşur ve adımla birlikte kaydedilir; bu yüzden her deneme aynı anahtarı alır.
        string? key = useKey ? $"{context.InstanceId}-booking" : null;
        await context.CallActivityAsync(ActivityName, new Booking(context.InstanceId, key), options);
    }

    public static Task SendToTravelOfficeAsync(TaskActivityContext context, Booking booking)
    {
        bool firstAttempt = FailedOnce.TryAdd(booking.Id, true);

        TravelOffice.TryAdd(booking.Key ?? Guid.NewGuid().ToString(), booking.Id);

        // Rezervasyon seyahat ofisine ulaştı, ama bu adım bunu bildiremeden hatayla biter.
        return firstAttempt
            ? throw new HttpRequestException("Bağlantı gönderdikten sonra koptu.")
            : Task.CompletedTask;
    }
}

public record Booking(string Id, string? Key);

public record BookingReport(bool UsedKey, int BookingsAtTheTravelOffice);
