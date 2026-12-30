// Her model çağrısı para harcar. Her kullanıcı dakikada en fazla üç istek gönderebilir (429).

using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class LimitPerUser
{
    private const string LimitPolicy = "VacationPerUser";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddRateLimiter(options =>
        {
            // Varsayılan 503'tür, ama sunucuda sorun yoktur: bu kullanıcı çok fazla istek göndermiştir.
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Her kullanıcı ID'sinin kendi sayacı vardır: dakikada üç istek.
            options.AddPolicy(LimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 3, Window = TimeSpan.FromMinutes(1) }));
        });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/limit-per-user", AskAsync).RequireRateLimiting(LimitPolicy);
    }

    private async static Task<LimitedReply> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient.AsAIAgent(
                name: "TripIdeas",
                instructions: "En fazla beş kelimeyle bir tatil fikri öner.")
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new LimitedReply(response.Text);
    }
}

public record LimitedReply(string Answer);
