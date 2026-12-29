// Onay isteğine kimse karar vermeden yeni bir mesaj gelirse ne olduğunu gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_09_ToolApproval;

public static class NoDecision
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/no-decision", RunTwiceAsync);
    }

    private async static Task<NoDecisionResponse> RunTwiceAsync(string task, string nextQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = RoomAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);

        AgentResponse first = await agent.RunAsync(task, session, cancellationToken: cancellationToken);
        int openRequests = first.Messages.SelectMany(message => message.Contents).OfType<ToolApprovalRequestContent>().Count();

        // Kimse karar vermedi. Kullanıcı aynı session'da başka bir şey yazar.
        AgentResponse second = await agent.RunAsync(nextQuestion, session, cancellationToken: cancellationToken);

        // Framework bekleyen çağrıyı reddetti ve bunu tool sonucunun yerine modele bildirdi.
        string?[] toolResults =
            [.. second.Messages.SelectMany(message => message.Contents).OfType<FunctionResultContent>().Select(result => result.Result?.ToString())];

        return new NoDecisionResponse(openRequests, toolResults, second.Text, RoomAgent.ListFreeRooms());
    }
}

public record NoDecisionResponse(int OpenRequests, string?[] ToolResults, string Answer, string[] FreeRooms);
