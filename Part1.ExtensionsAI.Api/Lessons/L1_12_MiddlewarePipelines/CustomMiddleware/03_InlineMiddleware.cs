// Her çağrıya bugünün tarihini ekleyen bir middleware'i tek bir lambda ile yazar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.CustomMiddleware;

public static class InlineMiddleware
{
    private const string ClientKey = "inline-middleware";

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use(async (messages, options, next, cancellationToken) =>
            {
                // Çağrıdan önce: bugünün tarihini mesajların önüne koy.
                var today = new ChatMessage(ChatRole.System, $"Bugün {DateTime.UtcNow:dddd, yyyy-MM-dd}.");

                await next([today, .. messages], options, cancellationToken);

                // Buradaki kod çağrıdan sonra çalışır.
            });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/inline-middleware", AskAsync);
    }

    private async static Task<InlineMiddlewareResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new InlineMiddlewareResponse(response.Text);
    }
}

public record InlineMiddlewareResponse(string Answer);
