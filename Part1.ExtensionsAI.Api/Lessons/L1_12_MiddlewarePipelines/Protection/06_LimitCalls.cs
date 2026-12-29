// Dakikadaki model çağrısı sayısını sınırlayan bir middleware ekler ve fazlasını 429 ile reddeder.

using System.Threading.RateLimiting;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Protection;

public static class LimitCalls
{
    private const string ClientKey = "limit-calls";

    // Pipeline: çağrı sınırı, kişisel verileri çıkarma, ardından normal istemci (telemetri ve model).
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .UseCallLimit(callsPerMinute: 2)
            .UsePrivateDataRemoval();
    }

    private static ChatClientBuilder UseCallLimit(this ChatClientBuilder builder, int callsPerMinute)
    {
        var limiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            PermitLimit = callsPerMinute,
            Window = TimeSpan.FromMinutes(1)
        });

        return builder.Use(async (messages, options, next, cancellationToken) =>
        {
            using RateLimitLease lease = await limiter.AcquireAsync(cancellationToken: cancellationToken);
            if (!lease.IsAcquired)
            {
                // next olmadan çağrı burada durur ve model hiç çağrılmaz.
                throw new CallLimitException();
            }

            await next(messages, options, cancellationToken);
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/limit-calls", AskAsync);
    }

    private async static Task<IResult> AskAsync(LimitCallsRequest request, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        try
        {
            ChatResponse response = await chatClient.GetResponseAsync(request.Message, cancellationToken: cancellationToken);
            return Results.Ok(new LimitCallsResponse(response.Text));
        }
        catch (CallLimitException exception)
        {
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status429TooManyRequests);
        }
    }
}

public class CallLimitException() : Exception("Modele çok fazla çağrı yapıldı. Bir dakika sonra yeniden deneyin.");

public record LimitCallsRequest(string Message);

public record LimitCallsResponse(string Answer);
