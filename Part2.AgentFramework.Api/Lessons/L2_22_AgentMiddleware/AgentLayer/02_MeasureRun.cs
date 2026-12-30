// Agent'a, her çalıştırmanın süresini ölçen bir agent run middleware'i ekler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.AgentLayer;

public static class MeasureRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/measure-run", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, RunTimer timer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Build yeni bir agent döndürür. Eski agent değişmez.
        AIAgent agent = CinemaAgent.Create(chatClient)
            .AsBuilder()
            .Use(runFunc: timer.MeasureAsync, runStreamingFunc: timer.MeasureStreamingAsync)
            .Build()
            .WithTelemetry();

        // Çağıran kod middleware'i bilmez. Süre log'da görünür.
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new MeasureRunResponse(response.Text));
    }
}

public record MeasureRunResponse(string Answer);
