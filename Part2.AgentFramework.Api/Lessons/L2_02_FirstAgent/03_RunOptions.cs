using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_02_FirstAgent;

public static class RunOptions
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/run-options", RunWithOptionsAsync);
    }

    private static async Task<RunOptionsResponse> RunWithOptionsAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskOrganizer",
                instructions: "Break the user's task into at most five short, numbered steps. Return only the steps.")
            .WithTelemetry();

        // These options are valid for one run. The instructions are added to the agent's own instructions.
        var options = new ChatClientAgentRunOptions(new ChatOptions
        {
            Instructions = "Write the steps in Spanish."
        });

        AgentResponse spanish = await agent.RunAsync(task, options: options, cancellationToken: cancellationToken);

        // The next run has no options, so the agent works as before.
        AgentResponse normal = await agent.RunAsync(task, cancellationToken: cancellationToken);

        return new RunOptionsResponse(spanish.Text, normal.Text);
    }
}

public record RunOptionsResponse(string WithOptions, string WithoutOptions);
