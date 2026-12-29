// Modelin önceki mesajları hatırlamadığını, bu yüzden geçmişin her çağrıda yeniden gönderilmesi gerektiğini gösterir.

using OpenAI;
using OpenAI.Chat;

namespace Part1.ExtensionsAI.Api.Lessons.L1_02_TokensContextTemperature.ContextWindow;

public static class SendTheHistory
{
    private const string Model = "openai/gpt-6-luna";

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/send-the-history", SendAsync);
    }

    private async static Task<SendTheHistoryResponse> SendAsync(SendTheHistoryRequest request, OpenAIClient openRouterClient, CancellationToken cancellationToken)
    {
        // Model yalnızca bu mesajları görür, başka hiçbir şey görmez.
        ChatMessage[] messages =
        [
            new SystemChatMessage("Sen bir otel resepsiyonistisin. Tek bir kısa cümleyle cevap ver."),
            .. request.Messages.Select(ToChatMessage)
        ];

        ChatCompletion completion = await openRouterClient
            .GetChatClient(Model)
            .CompleteChatAsync(messages, cancellationToken: cancellationToken);

        return new SendTheHistoryResponse(completion.Content[0].Text, completion.Usage.InputTokenCount);
    }

    private static ChatMessage ToChatMessage(ChatTurn turn)
    {
        return turn.Role == "assistant"
            ? new AssistantChatMessage(turn.Content)
            : new UserChatMessage(turn.Content);
    }
}

public record SendTheHistoryRequest(IReadOnlyList<ChatTurn> Messages);

public record ChatTurn(string Role, string Content);

public record SendTheHistoryResponse(string Answer, int InputTokens);
