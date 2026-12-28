using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class RunForAType
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-for-a-type", RunAsync);
    }

    private static async Task<IResult> RunAsync(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("The 'task' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The agent knows its job. It does not know any answer type.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "You help people prepare daily tasks. Use at most five items in every list.")
            .WithTelemetry();

        // Each run chooses the type of its answer.
        AgentResponse<TaskPlan> plan = await agent.RunAsync<TaskPlan>(
            $"Break this task into steps: {task}", cancellationToken: cancellationToken);

        AgentResponse<List<string>> shopping = await agent.RunAsync<List<string>>(
            $"What do I have to buy for this task? {task}", cancellationToken: cancellationToken);

        // The answers are normal C# objects, so the code can calculate with them.
        int totalMinutes = plan.Result.Steps.Sum(step => step.Minutes);

        return Results.Ok(new RunForATypeResponse(plan.Result, totalMinutes, shopping.Result));
    }
}

public record RunForATypeResponse(TaskPlan Plan, int TotalMinutes, IReadOnlyList<string> ShoppingList);
