// Agent'ın cevabını, yazıldıkça server-sent events ile çağırana gönderir.

using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class ServerSentEvents
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/server-sent-events", Stream);
    }

    private static IResult Stream(string? task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Girdiyi burada kontrol edin: ilk olaydan sonra 200 durum kodu çoktan gönderilmiştir.
        if (string.IsNullOrWhiteSpace(task))
        {
            return Results.Problem("'task' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Kullanıcının görevi için numaralı adımlardan oluşan ayrıntılı bir plan yaz. Her adımı tam bir paragrafla açıkla.")
            .WithTelemetry();

        return Results.ServerSentEvents(StreamRunAsync(agent, task, cancellationToken));
    }

    private async static IAsyncEnumerable<SseItem<AgentEvent>> StreamRunAsync(
        AIAgent agent,
        string task,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: cancellationToken))
        {
            // Güncellemenin kendisini değil, kendi küçük türünüzü gönderin.
            if (update.Text.Length > 0)
            {
                yield return new SseItem<AgentEvent>(new AgentEvent(update.AuthorName, update.Text), "text");
            }
        }

        // Çağırana, çalıştırmanın normal bittiğini söyler.
        yield return new SseItem<AgentEvent>(new AgentEvent(agent.Name, ""), "done");
    }
}

public record AgentEvent(string? Agent, string Text);
