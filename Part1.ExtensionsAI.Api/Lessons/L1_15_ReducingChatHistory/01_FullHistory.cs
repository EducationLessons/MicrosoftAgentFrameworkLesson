using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class FullHistory
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/full-history", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // The normal client sends every message.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        return Results.Ok(new FullHistoryResponse(response.Text, history.Count, response.Usage?.InputTokenCount));
    }
}

public record FullHistoryResponse(string Answer, int MessagesInHistory, long? InputTokens);
