// Bir konuşmaya sonraki bir istekte, API yeniden başlatılsa bile devam eder.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_17_SessionsLocalState.SavedState;

public static class ContinueLater
{
    // Bir klasör örneği basit tutar. API yeniden başlatılsa da içindekiler kalır.
    private readonly static string Folder = Path.Combine(Path.GetTempPath(), "lesson-2-17-sessions");

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/continue-later", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(string message, Guid? conversationId, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = TrainAgent.Create(chatClient);

        Guid id = conversationId ?? Guid.NewGuid();
        string file = Path.Combine(Folder, $"{id}.json");
        AgentSession session;

        // 1. Yeni konuşma için bir session oluştur ya da kaydedilmiş olanı yükle.
        if (conversationId is null)
        {
            session = await agent.CreateSessionAsync(cancellationToken);
        }
        else if (File.Exists(file))
        {
            JsonElement saved = JsonElement.Parse(await File.ReadAllTextAsync(file, cancellationToken));
            session = await agent.DeserializeSessionAsync(saved, cancellationToken: cancellationToken);
        }
        else
        {
            return Results.Problem("Böyle bir konuşma yok.", statusCode: StatusCodes.Status404NotFound);
        }

        // 2. Agent'ı çalıştır. Yeni mesajlar session'a eklenir.
        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        // 3. Session'ı yeniden kaydet. Bu adım olmazsa yeni mesajlar kaybolur.
        JsonElement updated = await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken);
        Directory.CreateDirectory(Folder);
        await File.WriteAllTextAsync(file, updated.GetRawText(), cancellationToken);

        return Results.Ok(new ChatReply(id, response.Text));
    }
}

public record ChatReply(Guid ConversationId, string Answer);
