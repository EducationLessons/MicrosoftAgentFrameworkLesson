using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class ChooseTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/choose-tools", AskBothAsync);
    }

    private static async Task<ChooseToolsResponse> AskBothAsync(string question, RoomTools roomTools, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Both agents have the same model and the same three tools.
        AIAgent roomAssistant = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "Help people with the meeting rooms. Answer in one or two short sentences. Use only what the tools return.",
                tools: roomTools.CreateTools())
            .WithTelemetry();

        // Only this agent has a rule that needs a second tool.
        AIAgent videoCallPlanner = chatClient
            .AsAIAgent(
                name: "VideoCallPlanner",
                instructions: """
                    Help people with the meeting rooms. Answer in one or two short sentences. Use only what the tools return.
                    Every meeting is a video call. Check the equipment first, and recommend only rooms with a camera.
                    """,
                tools: roomTools.CreateTools())
            .WithTelemetry();

        AgentResponse simple = await roomAssistant.RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse withRule = await videoCallPlanner.RunAsync(question, cancellationToken: cancellationToken);

        return new ChooseToolsResponse(RunResult.From(simple), RunResult.From(withRule));
    }
}

public record ChooseToolsResponse(RunResult RoomAssistant, RunResult VideoCallPlanner);
