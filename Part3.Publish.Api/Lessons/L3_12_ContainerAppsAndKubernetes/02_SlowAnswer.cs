// Model olmadan yavaş bir cevap gönderir. Böylece rolling update'i ücretsiz izleyebilirsiniz.

using System.Runtime.CompilerServices;

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public static class SlowAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/slow-answer", (int seconds, IHostApplicationLifetime lifetime, CancellationToken cancellationToken) =>
            seconds is < 1 or > 200
                ? Results.Problem("'seconds' 1 ile 200 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest)
                : new StreamedText(CountAsync(seconds, lifetime, cancellationToken)));
    }

    private async static IAsyncEnumerable<string> CountAsync(
        int seconds, IHostApplicationLifetime lifetime, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        for (int second = 1; second <= seconds; second++)
        {
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);

            // Kubernetes bu process'ten durmasını istedikten sonra true olur.
            string state = lifetime.ApplicationStopping.IsCancellationRequested ? "duruyor" : "çalışıyor";
            yield return $"{Environment.MachineName} {state} {second}/{seconds}\n";
        }

        yield return "[son]\n";
    }
}
