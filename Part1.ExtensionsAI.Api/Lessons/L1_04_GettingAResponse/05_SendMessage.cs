using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class SendMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/conversations/{id:guid}/messages", SendAsync);
    }

    private static async Task<IResult> SendAsync(Guid id, SendMessageRequest request, ConversationStore store, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return Results.Problem("The 'text' field is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        List<ChatMessage>? history = store.Find(id);
        if (history is null)
        {
            return Results.Problem("This conversation does not exist.", statusCode: StatusCodes.Status404NotFound);
        }

        // 1. Add the user's message.
        history.Add(new ChatMessage(ChatRole.User, request.Text));
        int messagesSent = history.Count;

        // 2. Send the whole history.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        // 3. Add the response, so the next call contains it.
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
