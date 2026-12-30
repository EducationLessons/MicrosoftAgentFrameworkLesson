// Uzak agent cevap vermediğinde ya da hata aldığında anlaşılır bir yanıt döndürür.

using A2A;
using Microsoft.Agents.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_37_CallingRemoteAgentsA2A;

public static class RemoteAgentNotReachable
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/remote-agent-not-reachable", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, ContractReviewAgent contractReview, CancellationToken cancellationToken)
    {
        try
        {
            AIAgent agent = await contractReview.ConnectAsync(cancellationToken);
            AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

            return Results.Ok(response.Text);
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException)
        {
            // HttpRequestException: bağlantı yok. OperationCanceledException: agent card beş saniye içinde gelmedi.
            return Results.Problem("Hukuk ekibinin agent'ına ulaşılamıyor. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        catch (A2AException)
        {
            // Uzak uygulama yanıt verdi, ama agent'ı hata aldı.
            return Results.Problem("Hukuk ekibinin agent'ı cevap veremedi.", statusCode: StatusCodes.Status502BadGateway);
        }
    }
}
