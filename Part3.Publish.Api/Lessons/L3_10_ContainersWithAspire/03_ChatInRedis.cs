// Session Redis'te durur. Konuşmayı her container sürdürebilir; değişen tek satır session store'dur.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir.
#pragma warning disable MAAI001

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;
using StackExchange.Redis;

namespace Part3.Publish.Api.Lessons.L3_10_ContainersWithAspire;

public static class ChatInRedis
{
    private const string AgentName = "PlantHelperInRedis";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(name: name, instructions: "İnsanların ev bitkilerine bakmasına yardım ediyorsun. Tek bir kısa cümleyle cevap ver.")
                .WithTelemetry())
            .WithSessionStore((services, _) => new RedisSessionStore(services.GetRequiredService<IConnectionMultiplexer>()));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/chat-in-redis", ChatAsync);
    }

    private static Task<IResult> ChatAsync(
        string message,
        Guid? conversationId,
        [FromKeyedServices(AgentName)] AIAgent agent,
        [FromKeyedServices(AgentName)] AgentSessionStore store,
        CancellationToken cancellationToken)
    {
        return ConversationTurn.RunAsync(message, conversationId, agent, store, "Redis", cancellationToken);
    }
}
