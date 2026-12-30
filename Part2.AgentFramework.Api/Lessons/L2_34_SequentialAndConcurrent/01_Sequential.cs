// Sıralı (sequential) kalıp: her agent, kendinden önceki agent'ın işini devam ettirir.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_34_SequentialAndConcurrent;

public static class Sequential
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/sequential", RunAsync);
    }

    private async static Task<IResult> RunAsync(string notes, bool onlyLastAnswer, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent writer = chatClient
            .AsAIAgent(name: "Writer", instructions: "Notlardan çekici bir iş ilanı yaz, en fazla 80 kelime.")
            .WithTelemetry();

        AIAgent factChecker = chatClient
            .AsAIAgent(name: "FactChecker", instructions: "İş ilanından, notlarda olmayan her iddiayı çıkar. Yalnızca düzeltilmiş ilanı yaz.")
            .WithTelemetry();

        AIAgent shortener = chatClient
            .AsAIAgent(name: "Shortener", instructions: "İş ilanının son hâlini en fazla 30 kelimeye kısalt. Yalnızca kısa ilanı yaz.")
            .WithTelemetry();

        // Listedeki sıra, çalışma sırasıdır. Agent'ları builder bağlar.
        // onlyLastAnswer: false = her agent bütün konuşmayı okur, true = yalnızca kendinden önceki agent'ın cevabını okur.
        Workflow workflow = AgentWorkflowBuilder.BuildSequential(onlyLastAnswer, writer, factChecker, shortener);

        return await TeamRunner.RunAsync(workflow, notes, cancellationToken) is { } run
            ? Results.Ok(run)
            : Results.Problem("Bir agent hata verdi.", statusCode: StatusCodes.Status502BadGateway);
    }
}
