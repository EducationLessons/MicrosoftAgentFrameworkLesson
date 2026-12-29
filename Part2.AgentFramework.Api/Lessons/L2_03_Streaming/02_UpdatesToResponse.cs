// Akışta gelen güncellemeleri toplar ve tek bir AgentResponse'ta birleştirir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_03_Streaming;

public static class UpdatesToResponse
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/updates-to-response", CollectAsync);
    }

    private async static Task<UpdatesToResponseResult> CollectAsync(string task, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "TaskPlanner",
                instructions: "Kullanıcının görevi için numaralı adımlardan oluşan ayrıntılı bir plan yaz. Her adımı tam bir paragrafla açıkla.")
            .WithTelemetry();

        List<AgentResponseUpdate> updates = [];

        await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(task, cancellationToken: cancellationToken))
        {
            // Metin içermeyenler dahil her güncellemeyi saklayın: token kullanımı bunlardan birindedir.
            updates.Add(update);
        }

        // Tüm güncellemeleri, RunAsync'in döndürdüğü türde birleştirir.
        AgentResponse response = updates.ToAgentResponse();

        return new UpdatesToResponseResult(
            updates.Count,
            [.. updates.Where(update => update.Text.Length > 0).Take(5).Select(update => new UpdatePiece(update.AuthorName, update.Text))],
            response.Text,
            response.Usage?.OutputTokenCount);
    }
}

public record UpdatePiece(string? AuthorName, string Text);

public record UpdatesToResponseResult(int UpdateCount, UpdatePiece[] FirstPieces, string Answer, long? OutputTokens);
