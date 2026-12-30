// Agent'ı uygulama başlarken bir kez kaydeder, endpoint onu parametre olarak alır. Hosting paketi gerekmez.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public static class InjectAgent
{
    private const string AgentName = "BikeAdvisor";

    public static void Register(WebApplicationBuilder builder)
    {
        // Singleton: bütün istekler aynı agent'ı kullanır. Agent konuşma tutmaz, bu yüzden bu güvenlidir.
        builder.Services.AddKeyedSingleton<AIAgent>(AgentName, (services, _) => services
            .GetRequiredService<IChatClient>()
            .AsAIAgent(
                name: AgentName,
                instructions: "Bir bisiklet tamirhanesinde müşterilere bakım konusunda yardım et. Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry());
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/inject-agent", AskAsync);
    }

    private async static Task<AdvisorReply> AskAsync(
        string question, [FromKeyedServices(AgentName)] AIAgent agent, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new AdvisorReply(response.Text);
    }
}

public record AdvisorReply(string Answer);
