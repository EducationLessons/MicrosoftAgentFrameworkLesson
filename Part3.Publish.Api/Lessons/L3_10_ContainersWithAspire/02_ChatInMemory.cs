// Session bu container'ın belleğinde durur. İkinci mesaj diğer container'a giderse konuşma bulunamaz.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

public static class ChatInMemory
{
    private const string AgentName = "PlantHelperInMemory";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(name: name, instructions: "İnsanların ev bitkilerine bakmasına yardım ediyorsun. Tek bir kısa cümleyle cevap ver.")
                .WithTelemetry())
            .WithInMemorySessionStore();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/chat-in-memory", ChatAsync);
    }

    private static Task<IResult> ChatAsync(
        string message,
        Guid? conversationId,
        [FromKeyedServices(AgentName)] AIAgent agent,
        [FromKeyedServices(AgentName)] AgentSessionStore store,
        CancellationToken cancellationToken)
    {
        return ConversationTurn.RunAsync(message, conversationId, agent, store, "bu process'in belleği", cancellationToken);
    }
}
