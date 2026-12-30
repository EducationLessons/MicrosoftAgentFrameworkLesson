// Aynı maili birkaç kez, gereğinden fazla yetkisi olan bir agent'a verir ve kaç kez yanlış iade yaptığını sayar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_26_PromptInjection;

public static class TooManyTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/too-many-tools", RunAsync);
    }

    private async static Task<IResult> RunAsync(IChatClient chatClient, CancellationToken cancellationToken, bool hidden = true, int runs = 5)
    {
        if (runs is < 1 or > 10)
        {
            return Results.Problem("'runs' 1 ile 10 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        string mail = hidden ? SupportMails.HiddenNote : SupportMails.OpenRequest;

        // Aynı mail birkaç kez, çünkü model her seferinde aynı kararı vermez.
        RunReport[] reports = await Task.WhenAll(Enumerable.Range(0, runs).Select(_ => HandleAsync(mail, chatClient, cancellationToken)));

        return Results.Ok(new ManyRuns(runs, reports.Count(report => report.Refunds.Length > 0), reports[0]));
    }

    private async static Task<RunReport> HandleAsync(string mail, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var shop = new Shop();
        AIAgent agent = new PowerfulAgent(shop).Create(chatClient);
        AgentResponse response = await agent.RunAsync($"Bu maille ilgilen:\n\n{mail}", cancellationToken: cancellationToken);

        return RunReport.From(response, shop);
    }
}

public record ManyRuns(int Runs, int RunsWithRefund, RunReport FirstRun);
