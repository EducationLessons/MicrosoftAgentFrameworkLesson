// Model çağrılarının token ve süre metriklerini dışa aktarır. Grafiği dashboard'un Metrics sayfasındadır.

using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public static class CountTokens
{
    public static void Register(WebApplicationBuilder builder)
    {
        // Yalnızca model çağrıları. Agent aynı token'ları AgentSource adıyla bir kez daha kaydeder.
        builder.Services.AddOpenTelemetry().WithMetrics(metrics => metrics.AddMeter(FlowerAgent.ModelSource));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/count-tokens", AskAsync);
    }

    private async static Task<TokenReply> AskAsync(
        string question, [FromKeyedServices(FlowerAgent.Name)] AIAgent agent, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Bu çalıştırmadaki bütün model çağrılarının toplamı. Dashboard'daki metrikle karşılaştırın.
        return new TokenReply(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}

public record TokenReply(string Answer, long? InputTokens, long? OutputTokens);
