// Kendi middleware sınıfımızı pipeline'a ekler; hem normal hem akış çağrılarında kullanır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.CustomMiddleware;

public static class MiddlewareClass
{
    private const string ClientKey = "middleware-class";

    public static void AddClient(IServiceCollection services)
    {
        // Builder bize sıradaki istemciyi verir. Logger dependency injection'dan gelir.
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use((innerClient, provider) =>
                new TokenLogChatClient(innerClient, provider.GetRequiredService<ILogger<TokenLogChatClient>>()));
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/middleware-class", AskAsync);
        lesson.MapGet("/middleware-class-streaming", StreamAsync);
    }

    private async static Task<MiddlewareClassResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new MiddlewareClassResponse(response.Text);
    }

    private async static Task<MiddlewareClassResponse> StreamAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Örneği kısa tutmak için modelden akış olarak alır ve güncellemeleri birleştirir.
        ChatResponse response = await chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken)
            .ToChatResponseAsync(cancellationToken);

        return new MiddlewareClassResponse(response.Text);
    }
}

public record MiddlewareClassResponse(string Answer);
