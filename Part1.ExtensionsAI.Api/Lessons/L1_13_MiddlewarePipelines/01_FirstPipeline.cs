using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class FirstPipeline
{
    private const string ClientKey = "first-pipeline";

    // Pipeline: logging, then the normal client.
    public static void AddClient(WebApplicationBuilder builder)
    {
        builder.Services.AddKeyedChatClient(ClientKey, services => services.GetRequiredService<IChatClient>())
            .UseLogging();

        // UseLogging writes at the Debug level, which is off by default.
        builder.Logging.AddFilter("Microsoft.Extensions.AI.LoggingChatClient", LogLevel.Debug);
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/first-pipeline", AskAsync);
    }

    private static async Task<IResult> AskAsync(string? question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("The 'question' query parameter is required.", statusCode: StatusCodes.Status400BadRequest);
        }

        // The endpoint does not know that there is a pipeline. It is still an IChatClient.
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new FirstPipelineResponse(response.Text));
    }
}

public record FirstPipelineResponse(string Answer);
