// Kayıtlı bir konuşmaya devam eder. API bu arada yeniden başlatılmış olsa bile çalışır.

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public static class ContinueChat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/continue-chat", ContinueAsync);
    }

    private async static Task<IResult> ContinueAsync(
        Guid conversationId, string message, HelpDeskAgent agent, RedisChatHistoryProvider history, CancellationToken cancellationToken)
    {
        // Bu kontrol olmazsa bilinmeyen bir ID, sessizce boş bir konuşma başlatır.
        // Gerçek bir uygulama burada konuşmanın bu kullanıcıya ait olduğunu da kontrol eder.
        if (!await history.ExistsAsync(conversationId))
        {
            return Results.Problem("Bu konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        return Results.Ok(await agent.SendAsync(conversationId, message, cancellationToken));
    }
}
