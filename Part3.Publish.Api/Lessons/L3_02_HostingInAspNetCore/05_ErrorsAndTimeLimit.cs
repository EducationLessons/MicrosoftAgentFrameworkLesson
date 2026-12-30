// Çağıran ayrılırsa, süre dolarsa ya da model hata verirse çalıştırmaya ne olduğunu gösterir.

using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using OpenAI;
using Part3.Publish.Api.Shared;

namespace Part3.Publish.Api.Lessons.L3_02_HostingInAspNetCore;

public partial class ErrorsAndTimeLimit
{
    private const string GuideWriter = "GuideWriter";
    private const string BrokenWriter = "BrokenWriter";

    public static void Register(WebApplicationBuilder builder)
    {
        builder.Services.AddRequestTimeouts();

        builder.AddAIAgent(GuideWriter, (services, name) =>
            CreateAgent(services.GetRequiredService<IChatClient>(), name));

        // Böyle bir model yok, bu yüzden OpenRouter her çağrıyı reddeder.
        builder.AddAIAgent(BrokenWriter, (services, name) =>
            CreateAgent(services.GetRequiredService<OpenAIClient>().GetChatClient("openai/no-such-model").AsIChatClient(), name));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        // Süre dolunca ASP.NET Core, CancellationToken'ı iptal eder ve 504 döndürür.
        lesson.MapGet("/time-limit", (string topic, [FromKeyedServices(GuideWriter)] AIAgent agent, ILogger<ErrorsAndTimeLimit> logger, CancellationToken cancellationToken) =>
            WriteAsync(topic, agent, logger, cancellationToken)).WithRequestTimeout(TimeSpan.FromSeconds(5));

        lesson.MapGet("/model-error", (string topic, [FromKeyedServices(BrokenWriter)] AIAgent agent, ILogger<ErrorsAndTimeLimit> logger, CancellationToken cancellationToken) =>
            WriteAsync(topic, agent, logger, cancellationToken));
    }

    private static AIAgent CreateAgent(IChatClient chatClient, string name)
    {
        return chatClient.AsAIAgent(name: name, instructions: "Verilen konuda ayrıntılı bir bisiklet bakım rehberi yaz.").WithTelemetry();
    }

    private async static Task<IResult> WriteAsync(string topic, AIAgent agent, ILogger logger, CancellationToken cancellationToken)
    {
        try
        {
            // Çağıran bağlantıyı kapatırsa aynı token iptal olur ve model çağrısı durur.
            AgentResponse response = await agent.RunAsync(topic, cancellationToken: cancellationToken);
            return Results.Ok(new Guide(response.Text));
        }
        catch (ClientResultException exception)
        {
            // Ayrıntı log'a gider, çağıran yalnızca genel bir mesaj görür.
            LogModelError(logger, exception, agent.Name);
            return Results.Problem("Model şu anda cevap vermiyor. Lütfen daha sonra yeniden deneyin.", statusCode: StatusCodes.Status502BadGateway);
        }
    }

    [LoggerMessage(LogLevel.Error, "{Agent} model hatası aldı")]
    private static partial void LogModelError(ILogger logger, Exception exception, string? agent);
}

public record Guide(string Text);
