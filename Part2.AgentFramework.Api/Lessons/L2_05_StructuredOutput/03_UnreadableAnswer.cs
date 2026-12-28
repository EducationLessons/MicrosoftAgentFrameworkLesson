using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class UnreadableAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/unreadable-answer", RunAsync);
    }

    private static async Task<IResult> RunAsync(
        string task, int? maxOutputTokens, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Break the user's task into at most five short steps.")
            .WithTelemetry();

        // A small limit cuts the answer off, so we can see the error.
        var options = new ChatClientAgentRunOptions(new ChatOptions { MaxOutputTokens = maxOutputTokens });

        // This line does not fail, even when the answer is not a TaskPlan.
        AgentResponse<TaskPlan> response = await agent.RunAsync<TaskPlan>(task, options: options, cancellationToken: cancellationToken);

        try
        {
            // Result reads the JSON, so the error appears here.
            return Results.Ok(response.Result);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException)
        {
            // JsonException: the text is not a TaskPlan. InvalidOperationException: there is no text.
            return Results.Problem(
                $"The agent did not return a complete plan. Finish reason: {response.FinishReason}. Text: '{response.Text}'",
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
