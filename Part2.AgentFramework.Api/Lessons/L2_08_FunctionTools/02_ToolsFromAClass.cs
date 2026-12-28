using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class ToolsFromAClass
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tools-from-a-class", AskAsync);
    }

    // ASP.NET Core creates RoomTools and gives it the services it needs.
    private static async Task<RunResult> AskAsync(string question, RoomTools roomTools, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "Help people with the meeting rooms. Answer in one or two short sentences. Use only what the tools return.",
                tools: roomTools.CreateTools())
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return RunResult.From(response);
    }
}
