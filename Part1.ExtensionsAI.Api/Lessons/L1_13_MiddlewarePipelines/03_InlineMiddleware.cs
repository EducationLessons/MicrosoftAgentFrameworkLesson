using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static class InlineMiddleware
{
    private const string ClientKey = "inline-middleware";

    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .Use(async (messages, options, next, cancellationToken) =>
            {
                // Before the call: put today's date in front of the messages.
                var today = new ChatMessage(ChatRole.System, $"Today is {DateTime.UtcNow:dddd, yyyy-MM-dd}.");

                await next([today, .. messages], options, cancellationToken);

                // Code here runs after the call.
            });
    }

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/inline-middleware", AskAsync);
    }

    private static async Task<InlineMiddlewareResponse> AskAsync(string question, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(question, cancellationToken: cancellationToken);

        return new InlineMiddlewareResponse(response.Text);
    }
}

public record InlineMiddlewareResponse(string Answer);
