using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_04_GettingAResponse;

public static class SystemMessage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/system-message", AskHelpDeskAsync);
    }

    private static async Task<SystemMessageResponse> AskHelpDeskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The system message tells the model how to behave. The user message holds the question.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "You are an IT help desk assistant. Answer in at most three short sentences."),
            new(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new SystemMessageResponse(response.Text);
    }
}

public record SystemMessageResponse(string Answer);
