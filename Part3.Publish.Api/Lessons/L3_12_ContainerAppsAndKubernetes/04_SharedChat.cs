// Konuşmayı Redis'te tutar. Böylece onu her pod sürdürebilir.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;
using StackExchange.Redis;

namespace Part3.Publish.Api.Lessons.L3_12_ContainerAppsAndKubernetes;

public static class SharedChat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/shared-chat", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(
        string message,
        Guid? conversationId,
        IChatClient chatClient,
        [FromKeyedServices("cache")] IConnectionMultiplexer redis,
        CancellationToken cancellationToken)
    {
        AIAgent guide = chatClient.AsAIAgent(
                name: "CityGuide",
                instructions: "Sen bir şehir rehberisin. Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        // ID'yi sunucu üretir. Gerçek bir uygulama, konuşmanın bu kullanıcıya ait olduğunu da kontrol eder.
        Guid id = conversationId ?? Guid.NewGuid();
        string key = $"lesson-3-12:chat:{id}";
        IDatabase database = redis.GetDatabase();

        RedisValue saved = await database.StringGetAsync(key);
        if (conversationId is not null && saved.IsNull)
        {
            return Results.Problem("Böyle bir konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentSession session = saved.IsNull
            ? await guide.CreateSessionAsync(cancellationToken)
            : await guide.DeserializeSessionAsync(JsonSerializer.Deserialize<JsonElement>((string)saved!), cancellationToken: cancellationToken);

        AgentResponse response = await guide.RunAsync(message, session, cancellationToken: cancellationToken);

        JsonElement state = await guide.SerializeSessionAsync(session, cancellationToken: cancellationToken);
        await database.StringSetAsync(key, state.GetRawText(), TimeSpan.FromHours(1));

        return Results.Ok(new SharedChatReply(id, Environment.MachineName, response.Text));
    }
}

public record SharedChatReply(Guid ConversationId, string Pod, string Answer);
