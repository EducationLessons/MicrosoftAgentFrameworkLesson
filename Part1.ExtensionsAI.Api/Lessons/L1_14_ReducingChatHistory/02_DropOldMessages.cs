// Eski mesajları modele göndermeyerek token kullanımını azaltır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class DropOldMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/drop-old-messages", AskAsync);
    }

    private async static Task<DropOldMessagesResponse> AskAsync(
        string question, [FromKeyedServices(ChatReducers.DroppingClient)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // Öncekiyle aynı çağrı. Bu istemcideki reducer, modele giderken eski mesajları atar.
        ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);

        // Reducer listeyi değiştirmez, bu yüzden listede hâlâ her mesaj vardır.
        return new DropOldMessagesResponse(response.Text, history.Count, response.Usage?.InputTokenCount);
    }
}

public record DropOldMessagesResponse(string Answer, int MessagesInHistory, long? InputTokens);
