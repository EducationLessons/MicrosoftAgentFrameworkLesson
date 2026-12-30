// Eşzamanlı (concurrent) kalıp: üç agent aynı ilana aynı anda bakar.

using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class Concurrent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/concurrent", RunAsync);
    }

    private async static Task<IResult> RunAsync(string ad, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Üç agent aynı ilanı aynı anda alır. Birbirlerinin cevabını görmezler.
        // Kendi aggregator'ınız yoksa sonuç, her agent'ın son mesajıdır.
        Workflow workflow = AgentWorkflowBuilder.BuildConcurrent(Reviewers.Create(chatClient));

        return await TeamRunner.RunAsync(workflow, ad, cancellationToken) is { } run
            ? Results.Ok(run)
            : Results.Problem("Bir agent hata verdi.", statusCode: StatusCodes.Status502BadGateway);
    }
}
