// Yeni bir konuşma başlatır. Konuşma ID'sini sunucu üretir, mesajları provider Redis'e kaydeder.

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public static class StartChat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-chat", StartAsync);
    }

    private async static Task<IResult> StartAsync(string? message, HelpDeskAgent agent, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'message' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // ID'yi çağıran seçemez. Gerçek bir uygulama burada ID'yi, oturum açmış kullanıcıyla birlikte kaydeder.
        var conversationId = Guid.NewGuid();

        return Results.Ok(await agent.SendAsync(conversationId, message, cancellationToken));
    }
}
