using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_21_RagApplication;

public static class AskWithoutDocuments
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-without-documents", AskAsync);
    }

    private static async Task<AskWithoutDocumentsResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The model gets only the question. It has never seen the documents of our gym.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "You are the assistant of a gym. Answer in at most two short sentences."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new AskWithoutDocumentsResponse(response.Text);
    }
}

public record AskWithoutDocumentsResponse(string Answer);
