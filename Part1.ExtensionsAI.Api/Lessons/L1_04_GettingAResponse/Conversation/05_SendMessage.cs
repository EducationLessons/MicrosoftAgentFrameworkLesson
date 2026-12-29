// Var olan bir konuşmaya mesaj ekler, geçmişin tamamını modele gönderir ve cevabı geçmişe kaydeder.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.Conversation;

public static class SendMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/conversations/{id:guid}/messages", SendAsync);
    }

    private async static Task<IResult> SendAsync(Guid id, SendMessageRequest request, ConversationStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return Results.Problem("'text' alanı zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        List<ChatMessage>? history = store.Find(id);
        if (history is null)
        {
            return Results.Problem("Böyle bir konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        // 1. Kullanıcının mesajını ekle.
        history.Add(new ChatMessage(ChatRole.User, request.Text));
        int messagesSent = history.Count;

        // 2. Geçmişin tamamını gönder.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        // 3. Yanıtı ekle, böylece sonraki çağrı onu da içerir.
        history.AddMessages(response);
        store.Save(id, history);

        return Results.Ok(new SendMessageResponse(
            response.Text,
            messagesSent,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount));
    }
}

public record SendMessageRequest(string? Text);

public record SendMessageResponse(string Answer, int MessagesSent, long? InputTokens, long? OutputTokens);
