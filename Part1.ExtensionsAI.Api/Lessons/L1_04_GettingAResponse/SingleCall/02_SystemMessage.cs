// System mesajıyla modele nasıl davranacağını söyler ve soruyu user mesajıyla gönderir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse.SingleCall;

public static class SystemMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/system-message", AskHelpDeskAsync);
    }

    private async static Task<SystemMessageResponse> AskHelpDeskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // System mesajı modele nasıl davranacağını söyler. User mesajı soruyu taşır.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Sen bir BT yardım masası asistanısın. En fazla üç kısa cümleyle cevap ver."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new SystemMessageResponse(response.Text);
    }
}

public record SystemMessageResponse(string Answer);
