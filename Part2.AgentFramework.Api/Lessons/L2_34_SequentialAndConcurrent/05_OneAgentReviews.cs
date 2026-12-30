// 03 ile aynı üç soru, tek agent ve tek model çağrısı ile: süreyi ve token sayısını karşılaştırmak için.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class OneAgentReviews
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-agent-reviews", RunAsync);
    }

    private async static Task<IResult> RunAsync(string ad, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // 03 ile aynı üç soru, tek agent'ta ve tek model çağrısında.
        AIAgent reviewer = chatClient
            .AsAIAgent(
                name: "Reviewer",
                instructions: $"""
                    İş ilanlarını inceliyorsun. Üç soruya bak ve her birine tek bir kısa cümleyle cevap ver.
                    Fairness: {Reviewers.Fairness}
                    Facts: {Reviewers.Facts}
                    Clarity: {Reviewers.Clarity}
                    """)
            .WithTelemetry();

        var watch = Stopwatch.StartNew();
        AgentResponse<AllReviews> response = await reviewer.RunAsync<AllReviews>(ad, cancellationToken: cancellationToken);

        return Results.Ok(new ReviewRun(
            response.Result,
            new Cost(watch.ElapsedMilliseconds, response.Usage?.InputTokenCount, response.Usage?.OutputTokenCount)));
    }
}

public record AllReviews(Review Fairness, Review Facts, Review Clarity);

public record ReviewRun(AllReviews Result, Cost Total);
