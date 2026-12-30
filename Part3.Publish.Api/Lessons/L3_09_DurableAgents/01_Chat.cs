// Konuşma bu process'in belleğinde değil, Durable Task Scheduler'dadır.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.DurableTask;
using Microsoft.DurableTask.Client;

namespace Part3.Publish.Api.Lessons.L3_09_DurableAgents;

public static class Chat
{
    private readonly static TimeSpan TimeLimit = TimeSpan.FromSeconds(60);

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/chat", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(string? message, Guid? conversationId, IServiceProvider services, DurableTaskClient client, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        Guid id = conversationId ?? Guid.NewGuid();
        var sessionId = new AgentSessionId(TripAgent.Name, id.ToString());

        // Bu kontrol olmasa, bilinmeyen bir ID sessizce yeni bir konuşma başlatırdı.
        if (conversationId is not null && await client.Entities.GetEntityAsync(sessionId, includeState: false, cancellationToken) is null)
        {
            return Results.Problem("Scheduler böyle bir konuşma bilmiyor.", statusCode: StatusCodes.Status404NotFound);
        }

        // Bu agent modeli burada çağırmaz. Mesajı scheduler'a gönderir ve cevabı bekler.
        AIAgent agent = services.GetDurableAgentProxy(TripAgent.Name);
        JsonElement savedSession = JsonSerializer.SerializeToElement(new { sessionId = sessionId.ToString() });
        AgentSession session = await agent.DeserializeSessionAsync(savedSession, cancellationToken: cancellationToken);

        // Model çağrısı başarısız olursa cevap hiç gelmez. Süre sınırı olmasa bu istek sonsuza kadar beklerdi.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeLimit);

        try
        {
            AgentResponse response = await agent.RunAsync(message, session, cancellationToken: timeout.Token);
            return Results.Ok(new ChatReply(id, response.Text, Environment.ProcessId));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Results.Problem("Agent zamanında cevap vermedi.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }
}

public record ChatReply(Guid ConversationId, string Answer, int ProcessId);
