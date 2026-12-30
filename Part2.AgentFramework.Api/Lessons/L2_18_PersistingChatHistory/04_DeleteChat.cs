// Kayıtlı bir konuşmayı bütün mesajlarıyla birlikte siler.

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public static class DeleteChat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapDelete("/delete-chat", DeleteAsync);
    }

    private async static Task<IResult> DeleteAsync(Guid conversationId, RedisChatHistoryProvider history)
    {
        return await history.DeleteAsync(conversationId)
            ? Results.NoContent()
            : Results.Problem("Bu konuşma yok.", statusCode: StatusCodes.Status404NotFound);
    }
}
