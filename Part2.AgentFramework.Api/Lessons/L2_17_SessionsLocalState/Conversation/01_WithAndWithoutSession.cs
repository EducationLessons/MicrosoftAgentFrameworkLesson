// Aynı iki mesajı session olmadan ve session ile gönderir, ikinci cevapları karşılaştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.Conversation;

public static class WithAndWithoutSession
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/with-and-without-session", CompareAsync);
    }

    private async static Task<IResult> CompareAsync(string? first, string? second, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(second))
        {
            return Results.Problem("'first' ve 'second' sorgu parametreleri zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = TrainAgent.Create(chatClient);

        // Session olmadan her çalıştırma yeni bir konuşmadır.
        await agent.RunAsync(first, cancellationToken: cancellationToken);
        AgentResponse withoutSession = await agent.RunAsync(second, cancellationToken: cancellationToken);

        // Aynı session ile ikinci çalıştırma birincinin devamıdır.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        await agent.RunAsync(first, session, cancellationToken: cancellationToken);
        AgentResponse withSession = await agent.RunAsync(second, session, cancellationToken: cancellationToken);

        return Results.Ok(new SessionComparison(
            new SecondAnswer(withoutSession.Text, withoutSession.Usage?.InputTokenCount),
            new SecondAnswer(withSession.Text, withSession.Usage?.InputTokenCount)));
    }
}

public record SessionComparison(SecondAnswer WithoutSession, SecondAnswer WithSession);

public record SecondAnswer(string Text, long? InputTokens);
