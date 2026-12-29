// Chat client'ın önüne loglama katmanı ekleyerek ilk middleware pipeline'ını kurar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Pipelines;

public static class FirstPipeline
{
    private const string ClientKey = "first-pipeline";

    // Pipeline: loglama, ardından normal istemci.
    public static void AddClient(WebApplicationBuilder builder)
    {
        builder.Services.AddKeyedChatClient(ClientKey, services => services.GetRequiredService<IChatClient>())
            .UseLogging();

        // UseLogging, varsayılan olarak kapalı olan Debug seviyesinde yazar.
        builder.Logging.AddFilter("Microsoft.Extensions.AI.LoggingChatClient", LogLevel.Debug);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/first-pipeline", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Endpoint bir pipeline olduğunu bilmez. O hâlâ bir IChatClient'tır.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new FirstPipelineResponse(response.Text));
    }
}

public record FirstPipelineResponse(string Answer);
