// Yavaş ya da hatalı bir çalıştırmayı bulmak: tool hata verirse isteği de hatalı işaretler ve exception'ı log'a yazar.

using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public partial class FindRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/find-run", AskAsync);
    }

    private async static Task<RunReply> AskAsync(
        string question, [FromKeyedServices(FlowerAgent.Name)] AIAgent agent, ILogger<FindRun> logger, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Tool hata verince agent exception fırlatmaz. Hatayı modele söyler, model de kibar bir cevap yazar.
        Exception? toolError = response.Messages
            .SelectMany(message => message.Contents)
            .OfType<FunctionResultContent>()
            .Select(result => result.Exception)
            .FirstOrDefault(exception => exception is not null);

        if (toolError is not null)
        {
            // İsteğin kendisini işaretler; böylece hatalı istekler aranınca bulunur.
            Activity.Current?.SetStatus(ActivityStatusCode.Error, "Agent'ın bir tool'u hata verdi.");
            LogToolFailed(logger, toolError, agent.Name);
        }

        return new RunReply(response.Text, toolError is not null, Activity.Current?.TraceId.ToString());
    }

    [LoggerMessage(LogLevel.Error, "{Agent} agent'ının bir tool'u hata verdi")]
    private static partial void LogToolFailed(ILogger logger, Exception exception, string? agent);
}

public record RunReply(string Answer, bool ToolFailed, string? TraceId);
