using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_07_DevUI;

public static class AskRegisteredAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/ask-registered-agent", RunAsync);
    }

    // The name selects the agent. This is the same object that DevUI uses.
    private static async Task<IResult> RunAsync(
        string? question,
        [FromKeyedServices(RegisterAgents.DayPlanner)] AIAgent agent,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new RegisteredAgentResponse(agent.Name, response.Text));
    }
}

public record RegisteredAgentResponse(string? AgentName, string Answer);
