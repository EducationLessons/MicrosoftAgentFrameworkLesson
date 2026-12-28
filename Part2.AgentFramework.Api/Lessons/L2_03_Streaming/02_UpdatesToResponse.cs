using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class UpdatesToResponse
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/updates-to-response", CollectAsync);
    }

    private static async Task<UpdatesToResponseResult> CollectAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Write a detailed plan with numbered steps for the user's task. Explain each step in a full paragraph.")
            .WithTelemetry();

        List<AgentResponseUpdate> updates = [];

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: cancellationToken))
        {
            // Keep every update, also the ones without text: one of them holds the token usage.
            updates.Add(update);
        }

        // Joins all updates into the same type that RunAsync returns.
        AgentResponse response = updates.ToAgentResponse();

        return new UpdatesToResponseResult(
            updates.Count,
            [.. updates.Where(update => update.Text.Length > 0).Take(5).Select(update => new UpdatePiece(update.AuthorName, update.Text))],
            response.Text,
            response.Usage?.OutputTokenCount);
    }
}

public record UpdatePiece(string? AuthorName, string Text);

public record UpdatesToResponseResult(int UpdateCount, UpdatePiece[] FirstPieces, string Answer, long? OutputTokens);
