// 01 ile aynı iş, tek agent ile: süreyi ve token sayısını karşılaştırmak için.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class OneAgentWrites
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-agent-writes", RunAsync);
    }

    private async static Task<IResult> RunAsync(string notes, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // 01 ile aynı iş: üç talimatın hepsi tek agent'ta.
        AIAgent writer = chatClient
            .AsAIAgent(
                name: "Writer",
                instructions: """
                    Notlardan çekici bir iş ilanı yaz, en fazla 30 kelime.
                    Notlarda olmayan hiçbir iddiayı ekleme. Yalnızca ilanı yaz.
                    """)
            .WithTelemetry();

        var watch = Stopwatch.StartNew();
        AgentResponse response = await writer.RunAsync(notes, cancellationToken: cancellationToken);

        return Results.Ok(new OneAgentRun(
            response.Text,
            new Cost(watch.ElapsedMilliseconds, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount)));
    }
}

public record OneAgentRun(string Result, Cost Total);
