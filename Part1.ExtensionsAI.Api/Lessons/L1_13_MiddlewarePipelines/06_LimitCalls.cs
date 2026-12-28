using System.Threading.RateLimiting;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class LimitCalls
{
    private const string ClientKey = "limit-calls";

    // Pipeline: call limit, remove private data, then the normal client (telemetry and model).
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
                // Without next, the call stops here and the model is never called.
                throw new CallLimitException();
            }

            await next(messages, options, cancellationToken);
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/limit-calls", AskAsync);
    }

    private static async Task<IResult> AskAsync(LimitCallsRequest request, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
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

public class CallLimitException() : Exception("Too many calls to the model. Try again in a minute.");

public record LimitCallsRequest(string Message);

public record LimitCallsResponse(string Answer);
