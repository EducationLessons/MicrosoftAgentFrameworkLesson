using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class MiddlewareClass
{
    private const string ClientKey = "middleware-class";

    public static void AddClient(IServiceCollection services)
    {
        // The builder gives us the next client. The logger comes from dependency injection.
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use((innerClient, provider) =>
                new TokenLogChatClient(innerClient, provider.GetRequiredService<ILogger<TokenLogChatClient>>()));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/middleware-class", AskAsync);
        lesson.MapGet("/middleware-class-streaming", StreamAsync);
    }

    private static async Task<MiddlewareClassResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new MiddlewareClassResponse(response.Text);
    }

    private static async Task<MiddlewareClassResponse> StreamAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Streams from the model and joins the updates, to keep the example short.
        ChatResponse response = await chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken)
            .ToChatResponseAsync(cancellationToken);

        return new MiddlewareClassResponse(response.Text);
    }
}

public record MiddlewareClassResponse(string Answer);
