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
        // Your code builds the full list of messages, and it must do so for every call.
        ChatMessage[] messages =
        [
            new ChatMessage(ChatRole.System, "You are an IT help desk assistant. Answer in at most three short sentences."),
            new ChatMessage(ChatRole.User, question)
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return new ChatClientResponse(response.Text, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount);
    }
}

public record ChatClientResponse(string Answer, long? InputTokens, long? OutputTokens);
