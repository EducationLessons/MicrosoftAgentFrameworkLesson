// Agent API'nin içinde çalışır; konuşma da yalnızca bu process'in belleğindedir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_01_ChoosingHosting;

public static class Chat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/chat", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(string? message, Guid? conversationId, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = TripAgent.Create(chatClient);
        Guid id = conversationId ?? Guid.NewGuid();
        AgentSession? session;

        if (conversationId is null)
        {
            session = await agent.CreateSessionAsync(cancellationToken);
            ProcessMemory.Conversations[id] = session;
        }
        else if (!ProcessMemory.Conversations.TryGetValue(id, out session))
        {
            // Yeniden başlatmadan sonra geçerli bir ID de buraya düşer.
            return Results.Problem("Bu process böyle bir konuşma bilmiyor.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        return Results.Ok(new ChatReply(id, response.Text));
    }
}

public record ChatReply(Guid ConversationId, string Answer);
