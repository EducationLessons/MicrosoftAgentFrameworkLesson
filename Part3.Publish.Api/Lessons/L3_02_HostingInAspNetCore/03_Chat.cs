// Konuşmayı bir ID ile sürdürür. Session'lar, agent ile birlikte kaydedilen bir store'da durur.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir. Onu yalnızca bu dosya kullanır.
#pragma warning disable MAAI001

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public static class Chat
{
    private const string AgentName = "FrontDesk";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(name: name, instructions: "Bir bisiklet tamirhanesinin danışmasısın. Tek bir kısa cümleyle cevap ver.")
                .WithTelemetry())
            .WithInMemorySessionStore();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/chat", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(
        string message,
        Guid? conversationId,
        [FromKeyedServices(AgentName)] AIAgent agent,
        [FromKeyedServices(AgentName)] AgentSessionStore store,
        CancellationToken cancellationToken)
    {
        // Yeni konuşmanın ID'sini sunucu üretir. Gerçek bir uygulama, konuşmanın bu kullanıcıya ait olduğunu da kontrol eder.
        Guid id = conversationId ?? Guid.NewGuid();
        var key = new AgentSessionStoreKey(id.ToString());

        AgentSession? session = conversationId is null
            ? await agent.CreateSessionAsync(cancellationToken)
            : await store.GetSessionAsync(agent, key, cancellationToken);

        if (session is null)
        {
            return Results.Problem("Böyle bir konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        // Store kendiliğinden kaydetmez. Çalıştırma yarıda kalırsa bu satıra gelinmez ve eski konuşma bozulmaz.
        await store.SaveSessionAsync(agent, key, session, cancellationToken);

        return Results.Ok(new ChatReply(id, response.Text));
    }
}

public record ChatReply(Guid ConversationId, string Answer);
