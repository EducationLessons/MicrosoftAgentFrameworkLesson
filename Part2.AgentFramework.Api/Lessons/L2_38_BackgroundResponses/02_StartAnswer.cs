// Uzun bir cevabı başlatır ve cevap daha oluşmadan hemen bir iş ID'si döndürür.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Part2.AgentFramework.Api.Lessons.L2_38_BackgroundResponses;

public static class StartAnswer
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/start-answer", StartAsync);
    }

    private async static Task<IResult> StartAsync(
        string question,
        [FromKeyedServices(BackgroundAgent.ClientKey)] IChatClient chatClient,
        AnswerJobs jobs,
        CancellationToken cancellationToken,
        int timeLimitSeconds = 60)
    {
        AIAgent agent = BackgroundAgent.Create(chatClient);
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        var options = new AgentRunOptions { AllowBackgroundResponses = true };

        AgentResponse response = await agent.RunAsync(question, session, options, cancellationToken);

        // Token yok: sağlayıcı doğrudan cevap verdi, beklenecek bir şey yok.
        if (response.ContinuationToken is null)
        {
            return Results.Ok(new FinishedAnswer(response.Text));
        }

        // Sonraki isteğin ihtiyaç duyduğu her şeyi sakla: session ve token.
        string jobId = Guid.NewGuid().ToString("N");
        jobs.Save(jobId, new AnswerJob(
            StartedAt: DateTimeOffset.UtcNow,
            TimeLimit: TimeSpan.FromSeconds(timeLimitSeconds),
            Session: await agent.SerializeSessionAsync(session, cancellationToken: cancellationToken),
            Token: response.ContinuationToken.ToBytes().ToArray(),
            Answer: null));

        return Results.Accepted($"/2-38/check-answer/{jobId}", new StartedAnswer(jobId));
    }
}

public record StartedAnswer(string JobId);

public record FinishedAnswer(string Answer);
