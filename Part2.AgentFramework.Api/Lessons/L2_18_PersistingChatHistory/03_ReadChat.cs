// Kayıtlı bir konuşmanın mesajlarını modeli çağırmadan okur; örneğin sohbet ekranını yeniden doldurmak için.

using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public static class ReadChat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-chat", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(Guid conversationId, RedisChatHistoryProvider history)
    {
        ChatMessage[] messages = await history.GetMessagesAsync(conversationId);

        // Redis'te boş liste olmaz: mesaj yoksa konuşma da yoktur.
        return messages.Length == 0
            ? Results.Problem("Bu konuşma yok.", statusCode: StatusCodes.Status404NotFound)
            : Results.Ok(messages.Select(message => new SavedMessage(message.Role.Value, message.Text)));
    }
}

public record SavedMessage(string Role, string Text);
