// Eski mesajları atmak yerine modele özetletir ve soruyu bu özetle birlikte gönderir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class SummarizeOldMessages
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/summarize-old-messages", AskAsync);
    }

    private async static Task<SummarizeOldMessagesResponse> AskAsync(
        string question, IChatReducer reducer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        List<ChatMessage> history = SampleConversation.Create();
        history.Add(new ChatMessage(ChatRole.User, question));

        // UseChatReducer bu adımı sizin yerinize yapar. Burada sonucu görmek için kendimiz yapıyoruz.
        // Özeti yazmak için modeli bir kez çağırır.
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
