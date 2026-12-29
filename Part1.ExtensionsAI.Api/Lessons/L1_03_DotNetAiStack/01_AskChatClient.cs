// Soruyu Microsoft.Extensions.AI'ın IChatClient arayüzüyle sorar; mesaj listesini bizim kodumuz oluşturur.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_03_DotNetAiStack;

public static class AskChatClient
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-chat-client", AskAsync);
    }

    private async static Task<ChatClientResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Mesajların tam listesini sizin kodunuz oluşturur ve bunu her çağrıda yapmak zorundadır.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Sen bir BT yardım masası asistanısın. En fazla üç kısa cümleyle cevap ver."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new ChatClientResponse(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}

public record ChatClientResponse(string Answer, long? InputTokens, long? OutputTokens);
