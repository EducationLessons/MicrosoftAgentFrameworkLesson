using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class DropOldMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/drop-old-messages", AskAsync);
    }

    private static async Task<DropOldMessagesResponse> AskAsync(
        string question, [FromKeyedServices(ChatReducers.DroppingClient)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // The same call as before. The reducer in this client drops the old messages on the way to the model.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        // The reducer does not change the list, so it still has every message.
        return new DropOldMessagesResponse(response.Text, history.Count, response.Usage?.InputTokenCount);
    }
}

public record DropOldMessagesResponse(string Answer, int MessagesInHistory, long? InputTokens);
