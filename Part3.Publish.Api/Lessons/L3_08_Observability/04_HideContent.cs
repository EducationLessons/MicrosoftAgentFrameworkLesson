// Mesaj metinlerini trace'e yazan ve yazmayan iki agent'ı karşılaştırır.

using System.Diagnostics;
using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public static class HideContent
{
    private const string PrivateName = "PrivateFlowerHelper";

    public static void Register(WebApplicationBuilder builder)
    {
        // Ortam değişkeni ne derse desin, bu agent mesajları hiç kaydetmez.
        builder.Services.AddKeyedSingleton<AIAgent>(PrivateName, (services, _) =>
            FlowerAgent.Create(services, PrivateName, hideContent: true));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        // Gövdeli POST: müşterinin yazdığı metin URL'de olmamalıdır, çünkü URL'ler birçok yerde log'lanır.
        lesson.MapPost("/show-content", (CustomerQuestion body, [FromKeyedServices(FlowerAgent.Name)] AIAgent agent, CancellationToken cancellationToken) =>
            AskAsync(body, agent, cancellationToken));

        lesson.MapPost("/hide-content", (CustomerQuestion body, [FromKeyedServices(PrivateName)] AIAgent agent, CancellationToken cancellationToken) =>
            AskAsync(body, agent, cancellationToken));
    }

    private async static Task<TracedReply> AskAsync(CustomerQuestion body, AIAgent agent, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(body.Question, cancellationToken: cancellationToken);

        return new TracedReply(response.Text, Activity.Current?.TraceId.ToString());
    }
}

public record CustomerQuestion(string Question);
