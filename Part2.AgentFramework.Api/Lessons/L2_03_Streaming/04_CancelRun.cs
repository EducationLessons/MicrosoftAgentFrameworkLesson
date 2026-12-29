// Çalışan bir agent'ı süre dolunca iptal eder ve o ana kadar gelen kısmi cevabı döndürür.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class CancelRun
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/cancel-run", RunAndCancelAsync);
    }

    private async static Task<CancelRunResponse> RunAndCancelAsync(
        string task, double seconds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Kullanıcının görevi için numaralı adımlardan oluşan ayrıntılı bir plan yaz. Her adımı tam bir paragrafla açıkla.")
            .WithTelemetry();

        // Zamanlayıcı ya da bağlantısını kesen çağıran tarafından iptal edildi.
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stop.CancelAfter(TimeSpan.FromSeconds(seconds));

        List<AgentResponseUpdate> updates = [];
        bool cancelled = false;

        try
        {
            await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: stop.Token))
            {
                updates.Add(update);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            cancelled = true;
        }

        // Durdurmadan önce gelen güncellemeler yine bir AgentResponse oluşturur, ama yalnızca kısmi bir yanıt.
        AgentResponse partial = updates.ToAgentResponse();

        return new CancelRunResponse(cancelled, partial.Text, partial.Usage?.OutputTokenCount);
    }
}

public record CancelRunResponse(bool Cancelled, string Answer, long? OutputTokens);
