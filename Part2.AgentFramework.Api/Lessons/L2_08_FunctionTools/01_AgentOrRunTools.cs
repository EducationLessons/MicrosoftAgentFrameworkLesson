using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class AgentOrRunTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-or-run-tools", RunTwiceAsync);
    }

    private static async Task<IResult> RunTwiceAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // This tool belongs to the agent. It is there in every run.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "OfficeAssistant",
                instructions: "Answer questions about the office in one or two short sentences. Use only what the tools return.",
                tools: [AIFunctionFactory.Create(GetRoomFloor)])
            .WithTelemetry();

        // This tool is added for one run. The agent's own tool stays available.
        var options = new ChatClientAgentRunOptions(new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(GetGuestWifiCode)]
        });

        AgentResponse withRunTool = await agent.RunAsync(question, options: options, cancellationToken: cancellationToken);

        // The next run has only the agent's tool again.
        AgentResponse withoutRunTool = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AgentOrRunToolsResponse(RunResult.From(withRunTool), RunResult.From(withoutRunTool)));
    }

    [Description("Returns the floor of a meeting room, or null when the room does not exist.")]
    private static int? GetRoomFloor([Description("The room name, for example Lake")] string room) => room switch
    {
        "Lake" => 1,
        "Forest" => 2,
        "Harbor" => 3,
        _ => null
    };

    [Description("Returns today's Wi-Fi code for guests.")]
    private static string GetGuestWifiCode() => "GREEN-TEA-42";
}

public record AgentOrRunToolsResponse(RunResult WithRunTool, RunResult WithoutRunTool);
