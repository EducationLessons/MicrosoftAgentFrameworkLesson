// Agent'a eklenen middleware ile tek bir çalıştırmaya eklenen middleware'i ve çalışma sıralarını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_23_ScopeAndSharedState.Scope;

public static class EveryRunOrOneRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/every-run-or-one-run", RunThreeTimesAsync);
    }

    private async static Task<IResult> RunThreeTimesAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Agent yalnızca bu istek için yaşar. Bu yüzden middleware'in bu listeyi kullanması burada güvenlidir.
        List<string> steps = [];

        // Agent kapsamı: middleware agent'ın parçasıdır ve her çalıştırmada çalışır.
        AIAgent agent = chatClient
            .AsAIAgent(name: "ParcelHelper", instructions: "Kargo sorularını tek bir kısa cümleyle cevapla.")
            .AsBuilder()
            .Use(async (messages, session, options, next, token) =>
            {
                steps.Add("audit (agent): önce");
                await next(messages, session, options, token);
                steps.Add("audit (agent): sonra");
            })
            .Build()
            .WithTelemetry();

        await agent.RunAsync(question, cancellationToken: cancellationToken);
        string[] firstRun = [.. steps];
        steps.Clear();

        // Çalıştırma kapsamı: agent'ı saran yeni bir nesne. Asıl agent değişmez.
        await agent
            .AsBuilder()
            .Use(async (messages, session, options, next, token) =>
            {
                steps.Add("debug (çalıştırma): önce");
                await next(messages, session, options, token);
                steps.Add("debug (çalıştırma): sonra");
            })
            .Build()
            .RunAsync(question, cancellationToken: cancellationToken);
        string[] secondRun = [.. steps];
        steps.Clear();

        await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new ScopeResult(firstRun, secondRun, [.. steps]));
    }
}

public record ScopeResult(string[] FirstRun, string[] SecondRunWithDebug, string[] ThirdRun);
