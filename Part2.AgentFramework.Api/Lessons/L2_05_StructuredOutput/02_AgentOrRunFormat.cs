using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_05_StructuredOutput;

public static class AgentOrRunFormat
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-or-run-format", RunBothAsync);
    }

    private static async Task<AgentOrRunFormatResponse> RunBothAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // The format is a part of this agent, so every run returns a plan as JSON.
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "TaskOrganizer",
                ChatOptions = new ChatOptions
                {
                    Instructions = "Break the user's task into at most three short steps.",
                    ResponseFormat = ChatResponseFormat.ForJsonSchema<TaskPlan>()
                }
            })
            .WithTelemetry();

        // No type here: the answer is a normal AgentResponse, and its Text is the JSON.
        AgentResponse json = await agent.RunAsync(task, cancellationToken: cancellationToken);

        // The format of a single run replaces the format of the agent.
        var options = new AgentRunOptions { ResponseFormat = ChatResponseFormat.Text };
        AgentResponse text = await agent.RunAsync(task, options: options, cancellationToken: cancellationToken);

        return new AgentOrRunFormatResponse(json.Text, text.Text);
    }
}

public record AgentOrRunFormatResponse(string WithAgentFormat, string WithRunFormat);
