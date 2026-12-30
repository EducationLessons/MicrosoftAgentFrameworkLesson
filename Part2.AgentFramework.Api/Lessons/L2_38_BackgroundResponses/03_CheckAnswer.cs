// Her istekte sağlayıcıya bir kez cevabın hazır olup olmadığını sorar ve süre sınırından sonra vazgeçer.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

public static class CheckAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/check-answer/{jobId}", CheckAsync);
    }

    private async static Task<IResult> CheckAsync(
        string jobId,
        [FromKeyedServices(BackgroundAgent.ClientKey)] IChatClient chatClient,
        AnswerJobs jobs,
        HttpResponse httpResponse,
        CancellationToken cancellationToken)
    {
        if (jobs.Find(jobId) is not { } job)
        {
            return Results.Problem($"'{jobId}' ID'li bir iş yok.", statusCode: StatusCodes.Status404NotFound);
        }

        // Cevap zaten burada, bu yüzden sağlayıcıya yeniden sorulmaz.
        if (job.Token is null)
        {
            return Results.Ok(new AnswerStatus("completed", job.Answer));
        }

        TimeSpan age = DateTimeOffset.UtcNow - job.StartedAt;
        if (age > job.TimeLimit)
        {
            return Results.Problem(
                $"Cevap {job.TimeLimit.TotalSeconds} saniyede hazır olmadı. Yeni bir cevap başlatın.",
                statusCode: StatusCodes.Status504GatewayTimeout);
        }

        AIAgent agent = BackgroundAgent.Create(chatClient);
        AgentSession session = await agent.DeserializeSessionAsync(job.Session, cancellationToken: cancellationToken);
        var options = new AgentRunOptions
        {
            AllowBackgroundResponses = true,
            ContinuationToken = ResponseContinuationToken.FromBytes(job.Token)
        };

        // Tek bir yoklama. Yeni mesaj yok: hangi cevabı istediğimizi token söyler.
        AgentResponse response = await agent.RunAsync(session, options, cancellationToken);

        jobs.Save(jobId, job with
        {
            Session = await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken),
            Token = response.ContinuationToken?.ToBytes().ToArray(),
            Answer = response.ContinuationToken is null ? response.Text : null
        });

        if (response.ContinuationToken is null)
        {
            return Results.Ok(new AnswerStatus("completed", response.Text));
        }

        // Cevap uzadıkça çağıran taraf da daha uzun beklemeli: 1 ile 30 saniye arası.
        httpResponse.Headers.RetryAfter = $"{Math.Clamp((int)age.TotalSeconds, 1, 30)}";

        return Results.Ok(new AnswerStatus("running", null));
    }
}

public record AnswerStatus(string Status, string? Answer);
