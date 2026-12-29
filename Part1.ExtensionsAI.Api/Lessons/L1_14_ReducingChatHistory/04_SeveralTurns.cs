// Birkaç tur süren bir sohbette tam geçmiş ile özetlenen geçmişin token kullanımını karşılaştırır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_14_ReducingChatHistory;

public static class SeveralTurns
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/several-turns", AskAsync);
    }

    private async static Task<List<TurnResponse>> AskAsync(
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
            // Her turun üç adımı. Reducer özeti bu listedeki bir mesajın üzerine yazar,
            // böylece sonraki tur onu yeniden kullanabilir.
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
