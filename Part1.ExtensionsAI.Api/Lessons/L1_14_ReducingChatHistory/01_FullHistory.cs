// Sohbet geçmişinin tamamını gönderir ve bunun kaç token harcadığını gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class FullHistory
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/full-history", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // Normal istemci her mesajı gönderir.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        return Results.Ok(new FullHistoryResponse(response.Text, history.Count, response.Usage?.InputTokenCount));
    }
}

public record FullHistoryResponse(string Answer, int MessagesInHistory, long? InputTokens);
