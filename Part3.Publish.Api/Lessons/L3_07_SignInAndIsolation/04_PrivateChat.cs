// Bu kimin konuşması? Aynı konuşma ID'si, iki kullanıcı için iki ayrı konuşmadır.

// Session store deneyseldir, bu yüzden derleyici MAAI001 hatası verir. Onu yalnızca bu dosya kullanır.
#pragma warning disable MAAI001

using System.Security.Claims;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class PrivateChat
{
    private const string AgentName = "VacationPlanner";

    public static void Register(WebApplicationBuilder builder)
    {
        builder
            .AddAIAgent(AgentName, (services, name) => services
                .GetRequiredService<IChatClient>()
                .AsAIAgent(name: name, instructions: "Bir çalışanın tatilini planlamasına yardım et. Tek bir kısa cümleyle cevap ver.")
                .WithTelemetry())
            .WithInMemorySessionStore();
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/private-chat/{conversationId}", ChatAsync);
    }

    private async static Task<PrivateChatReply> ChatAsync(
        string conversationId,
        string message,
        ClaimsPrincipal user,
        [FromKeyedServices(AgentName)] AIAgent agent,
        [FromKeyedServices(AgentName)] AgentSessionStore store,
        CancellationToken cancellationToken)
    {
        string userId = user.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Kullanıcı, anahtarın bir parçasıdır. Aynı konuşma ID'si başka bir kullanıcıdan gelirse başka bir anahtardır.
        AgentSessionStoreKey key = new AgentSessionStoreKey(conversationId).WithPartition("user", userId);

        AgentSession session = await store.GetOrCreateSessionAsync(agent, key, cancellationToken);
        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);
        await store.SaveSessionAsync(agent, key, session, cancellationToken);

        return new PrivateChatReply(userId, conversationId, response.Text);
    }
}

public record PrivateChatReply(string User, string ConversationId, string Answer);
