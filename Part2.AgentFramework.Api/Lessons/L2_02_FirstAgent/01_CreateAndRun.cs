using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class CreateAndRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/create-and-run", RunAsync);
    }

    private static async Task<IResult> RunAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("The 'task' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The agent is an object around the chat client. Creating it does not call the model.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Break the user's task into at most five short, numbered steps. Return only the steps.")
            .WithTelemetry();

        // This calls the model. The agent adds its instructions to the user's task.
        AgentResponse response = await agent.RunAsync(task, cancellationToken: cancellationToken);

        return Results.Ok(new CreateAndRunResponse(response.Text));
    }
}

public record CreateAndRunResponse(string Answer);
