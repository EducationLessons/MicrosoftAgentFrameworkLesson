using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class ServerSentEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-sent-events", Stream);
    }

    private static IResult Stream(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Check the input here: after the first event, the status 200 is already sent.
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("The 'task' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Write a detailed plan with numbered steps for the user's task. Explain each step in a full paragraph.")
            .WithTelemetry();

        return Results.ServerSentEvents(StreamRunAsync(agent, task, cancellationToken));
    }

    private static async IAsyncEnumerable<SseItem<AgentEvent>> StreamRunAsync(
        AIAgent agent,
        string task,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: cancellationToken))
        {
            // Send your own small type, not the update itself.
            if (update.Text.Length > 0)
            {
                yield return new SseItem<AgentEvent>(new AgentEvent(update.AuthorName, update.Text), "text");
            }
        }

        // Tells the caller that the run ended normally.
        yield return new SseItem<AgentEvent>(new AgentEvent(agent.Name, ""), "done");
    }
}

public record AgentEvent(string? Agent, string Text);
