// Karşılaştırma için: aynı iş, aynı tool'lar, ama harness olmayan normal bir agent.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_39_AgentHarness;

public static class PlainAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/plain-agent", RunAsync);
    }

    private async static Task<IResult> RunAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var counter = new CountingChatClient(chatClient);

        // Harness agent ile aynı talimat ve tool'lar, ama todo listesi ve mod yok.
        AIAgent agent = counter
            .AsAIAgent(name: "EventPlanner", instructions: EventAgent.Instructions, tools: EventTools.All)
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(task, cancellationToken: cancellationToken);

        return Results.Ok(new PlainResult(response.Text, counter.Cost));
    }
}

public record PlainResult(string Answer, Cost Cost);
