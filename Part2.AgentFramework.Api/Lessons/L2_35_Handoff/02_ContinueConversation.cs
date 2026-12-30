// Konuşma sonraki HTTP isteğinde sürer. Yeni mesaj, en son cevap veren agent'a gider.

using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_35_Handoff;

public static class ContinueConversation
{
    // Konuşmaları bu process'in belleğinde tutar. Yeniden başlatınca silinirler.
    private readonly static ConcurrentDictionary<Guid, JsonElement> Conversations = new();

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/continue-conversation", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(string message, Guid? conversationId, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var team = new SupportTeam(chatClient);

        AIAgent supportDesk = AgentWorkflowBuilder.CreateHandoffBuilderWith(team.Triage)
            .WithHandoffs(team.Triage, [team.Orders, team.Refunds])
            // Dönüş yolu: uzmanın cevaplayamadığı sorular için.
            .WithHandoffs([team.Orders, team.Refunds], team.Triage)
            // Sonraki mesaj Triage'a değil, en son cevap veren agent'a gider.
            .EnableReturnToPrevious()
            .Build()
            .AsAIAgent(name: "SupportDesk");

        AgentSession session;

        if (conversationId is null)
        {
            session = await supportDesk.CreateSessionAsync(cancellationToken);
        }
        else if (Conversations.TryGetValue(conversationId.Value, out JsonElement saved))
        {
            session = await supportDesk.DeserializeSessionAsync(saved, cancellationToken: cancellationToken);
        }
        else
        {
            return Results.Problem("Böyle bir konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        AgentResponse response = await supportDesk.RunAsync(message, session, cancellationToken: cancellationToken);

        if (AgentStep.HasError(response))
        {
            // Hiçbir şey kaydedilmez, bu yüzden müşteri aynı mesajı yeniden gönderebilir.
            return Results.Problem("Destek masası cevap veremedi.", statusCode: StatusCodes.Status502BadGateway);
        }

        Guid id = conversationId ?? Guid.NewGuid();
        Conversations[id] = await supportDesk.SerializeSessionAsync(session, cancellationToken: cancellationToken);

        return Results.Ok(new ChatReply(id, AgentStep.From(response)));
    }
}

public record ChatReply(Guid ConversationId, AgentStep[] Steps);
