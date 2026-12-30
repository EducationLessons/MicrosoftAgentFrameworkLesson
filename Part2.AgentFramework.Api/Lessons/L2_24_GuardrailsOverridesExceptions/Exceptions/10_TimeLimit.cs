// Bir çalıştırmaya süre sınırı koyar ve süre aşımını çağıranın iptalinden ayırır.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_24_GuardrailsOverridesExceptions.Exceptions;

public static class TimeLimit
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/time-limit", AskAsync);
    }

    private async static Task<IResult> AskAsync(string question, int seconds, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (seconds is < 1 or > 60)
        {
            return Results.Problem("'seconds' 1 ile 60 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "ParcelHelper",
                instructions: "Müşterilere kargoları konusunda yardım et. Kargo bilgilerini yalnızca tool'dan al. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(GetParcelSlowlyAsync)])
            .AsBuilder()
            .Use(runFunc: (messages, session, options, innerAgent, token) =>
                RunWithLimitAsync(messages, session, options, innerAgent, TimeSpan.FromSeconds(seconds), token), runStreamingFunc: null)
            .Build()
            .WithTelemetry();

        try
        {
            AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
            return Results.Ok(new TimeLimitResponse(response.Text));
        }
        catch (TimeoutException)
        {
            return Results.Problem("Cevap çok uzun sürdü. Lütfen yeniden deneyin.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
    }

    private async static Task<AgentResponse> RunWithLimitAsync(
        IEnumerable<ChatMessage> messages, AgentSession? session, AgentRunOptions? options, AIAgent innerAgent, TimeSpan limit, CancellationToken cancellationToken)
    {
        // Çağıran ya da süre: hangisi önce gelirse o iptal eder.
        using var limited = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limited.CancelAfter(limit);

        try
        {
            return await innerAgent.RunAsync(messages, session, options, limited.Token);
        }
        catch (OperationCanceledException exception) when (limited.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            // Çalıştırmayı yalnızca süre bitirdi. İptal eden çağıran yine OperationCanceledException alır.
            throw new TimeoutException($"Çalıştırma {limit.TotalSeconds} saniyeden uzun sürdü.", exception);
        }
    }

    // Tool, token'ı iletir. Bunu yapmasa çalıştırma beş saniyenin tamamını beklerdi.
    [Description("Bir kargonun durumunu döndürür.")]
    private async static Task<string> GetParcelSlowlyAsync([Description("Kargo kodu")] string code, CancellationToken cancellationToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
        return ParcelAgent.GetParcel(code);
    }
}

public record TimeLimitResponse(string Answer);
