// Her konuşmanın neden kendi session'ı olması gerektiğini gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.Conversation;

public static class OneSessionPerConversation
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-session-per-conversation", AskAsync);
    }

    private async static Task<AnswersToBora> AskAsync(string ayseSays, string boraAsks, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Tek bir agent bütün kullanıcılara hizmet edebilir. Konuşmaları session'lar ayırır.
        AIAgent agent = TrainAgent.Create(chatClient);
        AgentSession ayseSession = await agent.CreateSessionAsync(cancellationToken);
        AgentSession boraSession = await agent.CreateSessionAsync(cancellationToken);

        await agent.RunAsync(ayseSays, ayseSession, cancellationToken: cancellationToken);

        // Doğru: Bora'nın kendi session'ı var, bu yüzden agent Ayşe hakkında hiçbir şey bilmez.
        AgentResponse ownSession = await agent.RunAsync(boraAsks, boraSession, cancellationToken: cancellationToken);

        // Yanlış: Bora, Ayşe'nin session'ını ve onunla birlikte Ayşe'nin yazdığı her şeyi alır.
        AgentResponse sharedSession = await agent.RunAsync(boraAsks, ayseSession, cancellationToken: cancellationToken);

        return new AnswersToBora(ownSession.Text, sharedSession.Text);
    }
}

public record AnswersToBora(string OwnSession, string SharedSession);
