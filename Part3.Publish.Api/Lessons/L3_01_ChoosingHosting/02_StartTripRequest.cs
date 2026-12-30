// Uzun süren bir iş başlatır: model çağrısı, uzun bir bekleme ve bir model çağrısı daha.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

public static class StartTripRequest
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-trip-request", Start);
    }

    private static IResult Start(string? city, IChatClient chatClient, IHostApplicationLifetime lifetime, int waitSeconds = 60)
    {
        if (string.IsNullOrWhiteSpace(city) || waitSeconds is < 1 or > 600)
        {
            return Results.Problem("'city' zorunludur, 'waitSeconds' 1 ile 600 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        var id = Guid.NewGuid();

        // Kimse bu işi beklemez. İstek biter, iş bu process'in içinde devam eder.
        _ = RunAsync(id, city, TimeSpan.FromSeconds(waitSeconds), TripAgent.Create(chatClient), lifetime.ApplicationStopping);

        return Results.Accepted("/3-01/process-state", new StartedTripRequest(id));
    }

    private async static Task RunAsync(Guid id, string city, TimeSpan wait, AIAgent agent, CancellationToken stopping)
    {
        long tokens = 0;
        void Report(string status) => ProcessMemory.TripRequests[id] = new TripRequest(city, status, tokens);

        try
        {
            Report("1/3: plan yazılıyor");
            AgentSession session = await agent.CreateSessionAsync(stopping);
            AgentResponse plan = await agent.RunAsync($"{city} için bir günlük iş gezisi planla.", session, cancellationToken: stopping);
            tokens += plan.Usage?.TotalTokenCount ?? 0;

            // Bu bekleme, yöneticinin onayının yerini tutar. Gerçekte saatler ya da günler sürebilir.
            Report("2/3: onay bekleniyor");
            await Task.Delay(wait, stopping);

            Report("3/3: seyahat ofisine mesaj yazılıyor");
            AgentResponse mail = await agent.RunAsync("Plan onaylandı. Seyahat ofisine rezervasyon mesajını yaz.", session, cancellationToken: stopping);
            tokens += mail.Usage?.TotalTokenCount ?? 0;

            Report($"Bitti: {mail.Text}");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Report("Hata: model çağrısı başarısız oldu");
        }
    }
}

public record StartedTripRequest(Guid TripRequestId);
