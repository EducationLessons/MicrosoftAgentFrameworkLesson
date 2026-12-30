// Agent'ı çalıştırır ve cevapla birlikte trace'in ID'sini döndürür. Trace'i dashboard'da bu ID ile bulursunuz.

using System.Diagnostics;
using Microsoft.Agents.AI;

namespace Part3.Publish.Api.Lessons.L3_08_Observability;

public static class ReadTrace
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-trace", AskAsync);
    }

    private async static Task<TracedReply> AskAsync(
        string question, [FromKeyedServices(FlowerAgent.Name)] AIAgent agent, CancellationToken cancellationToken)
    {
        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        // Bu ID, istekte olan her şeyi birbirine bağlar.
        return new TracedReply(response.Text, Activity.Current?.TraceId.ToString());
    }
}

public record TracedReply(string Answer, string? TraceId);
