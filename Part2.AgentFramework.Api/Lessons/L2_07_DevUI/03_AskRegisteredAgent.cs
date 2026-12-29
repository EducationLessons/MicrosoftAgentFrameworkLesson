// Container'a kayıtlı bir agent'ı adıyla alır ve bir endpoint içinde çalıştırır.

using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class AskRegisteredAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-registered-agent", RunAsync);
    }

    // Agent'ı ad seçer. Bu, DevUI'ın kullandığı nesnenin aynısıdır.
    private async static Task<IResult> RunAsync(
        string? question,
        [FromKeyedServices(RegisterAgents.DayPlanner)] AIAgent agent,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new RegisteredAgentResponse(agent.Name, response.Text));
    }
}

public record RegisteredAgentResponse(string? AgentName, string Answer);
