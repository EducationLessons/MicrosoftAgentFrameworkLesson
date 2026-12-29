// Soruyu belgeler olmadan sorar ve modelin spor salonunun bilgilerine sahip olmadığını gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class AskWithoutDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-without-documents", AskAsync);
    }

    private async static Task<AskWithoutDocumentsResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Model yalnızca soruyu alır. Spor salonumuzun belgelerini hiç görmemiştir.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Sen bir spor salonunun asistanısın. En fazla iki kısa cümleyle cevap ver."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new AskWithoutDocumentsResponse(response.Text);
    }
}

public record AskWithoutDocumentsResponse(string Answer);
