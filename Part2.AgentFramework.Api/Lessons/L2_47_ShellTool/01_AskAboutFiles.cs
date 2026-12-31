// Shell tool'u olan agent'a dosyalar hakkında bir soru sorar; agent bir komut ister, ama komut onay gelmeden çalışmaz.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Tools.Shell;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_47_ShellTool;

public static class AskAboutFiles
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/ask-about-files", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string? question, IChatClient chatClient, LocalShellExecutor shell, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = FileAgent.Create(chatClient, shell);

        // Session, konuşmayı ve bekleyen komutu tutar.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);

        // Henüz hiçbir komut çalışmadı. Yanıtta cevap yerine modelin çalıştırmak istediği komut bulunur.
        return Results.Ok(PendingCommands.CreateReply(response, session));
    }
}
