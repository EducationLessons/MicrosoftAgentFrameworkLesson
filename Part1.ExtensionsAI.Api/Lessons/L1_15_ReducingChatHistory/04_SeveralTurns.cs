using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_15_ReducingChatHistory;

public static class SeveralTurns
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/several-turns", AskAsync);
    }

    private static async Task<List<TurnResponse>> AskAsync(
        SeveralTurnsRequest request,
        IChatClient normalClient,
        [FromKeyedServices(ChatReducers.SummarizingClient)] IChatClient summarizingClient,
        CancellationToken cancellationToken)
    {
        IChatClient chatClient = request.Summarize ? summarizingClient : normalClient;
        List<ChatMessage> history = SampleConversation.Create();
        List<TurnResponse> turns = [];

        foreach (string question in request.Questions)
        {
            // The three steps of every turn. The reducer writes the summary onto a message in this list,
            // so the next turn can use it again.
            history.Add(new ChatMessage(ChatRole.User, question));
            ChatResponse response = await chatClient.GetResponseAsync(history, cancellationToken: cancellationToken);
            history.AddMessages(response);

            turns.Add(new TurnResponse(response.Text, response.Usage?.InputTokenCount));
        }

        return turns;
    }
}

public record SeveralTurnsRequest(bool Summarize, IReadOnlyList<string> Questions);

public record TurnResponse(string Answer, long? InputTokens);
