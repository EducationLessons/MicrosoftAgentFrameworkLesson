using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class SummarizeOldMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/summarize-old-messages", AskAsync);
    }

    private static async Task<SummarizeOldMessagesResponse> AskAsync(
        string question, IChatReducer reducer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // UseChatReducer does this step for you. Here we do it ourselves, to see the result.
        // It calls the model once to write the summary.
        List<ChatMessage> reduced = [.. await reducer.ReduceAsync(history, cancellationToken)];

        ChatResponse response = await chatClient.GetResponseAsync(reduced, cancellationToken: cancellationToken);

        return new SummarizeOldMessagesResponse(
            response.Text,
            history.Count,
            response.Usage?.InputTokenCount,
            [.. reduced.Select(message => $"{message.Role}: {message.Text}")]);
    }
}

public record SummarizeOldMessagesResponse(string Answer, int MessagesInHistory, long? InputTokens, IReadOnlyList<string> SentMessages);
