// Uzak agent'a, yerel bir agent'a sorar gibi tek bir soru sorar.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class AskRemoteAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-remote-agent", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, ContractReviewAgent contractReview, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = await contractReview.ConnectAsync(cancellationToken);

        // Bu satırda agent'ın başka bir uygulamada çalıştığını gösteren hiçbir şey yoktur.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AskRemoteAgentResponse(agent.Name, response.Text, response.Usage?.TotalTokenCount));
    }
}

public record AskRemoteAgentResponse(string? Agent, string Answer, long? TotalTokens);
