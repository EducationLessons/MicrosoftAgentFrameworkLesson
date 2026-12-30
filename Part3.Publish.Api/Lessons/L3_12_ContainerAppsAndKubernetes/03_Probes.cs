// Platformun iki sorusunu cevaplar: bu process yaşıyor mu, istek alabilir mi?

using StackExchange.Redis;

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public static class Probes
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // Bu başarısız olursa platform container'ı yeniden başlatır. Bu yüzden process'in dışındaki hiçbir şeye bakmaz.
        lesson.MapGet("/live", () => "yaşıyor");

        // Bu başarısız olursa platform bu pod'a yeni istek göndermez. Modeli hiçbir zaman çağırmaz.
        lesson.MapGet("/ready", CheckAsync);
    }

    private async static Task<IResult> CheckAsync([FromKeyedServices("cache")] IConnectionMultiplexer redis)
    {
        try
        {
            await redis.GetDatabase().PingAsync();
            return Results.Text("hazır");
        }
        catch (Exception exception) when (exception is RedisException or TimeoutException)
        {
            return Results.Problem("Redis cevap vermiyor.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
