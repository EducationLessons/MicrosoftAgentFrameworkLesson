using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_13_MiddlewarePipelines;

public static partial class RemovePrivateData
{
    private const string ClientKey = "remove-private-data";

    // Pipeline: remove private data, then the normal client (telemetry and model).
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .UsePrivateDataRemoval();
    }

    public static ChatClientBuilder UsePrivateDataRemoval(this ChatClientBuilder builder)
    {
        return builder.Use((messages, options, next, cancellationToken) => next(messages.Select(Clean), options, cancellationToken));
    }

    // Returns a changed copy. The caller keeps the original message.
    private static ChatMessage Clean(ChatMessage message)
    {
        ChatMessage copy = message.Clone();
        copy.Contents = [.. message.Contents.Select(content => content is TextContent text ? new TextContent(Clean(text.Text)) : content)];
        return copy;
    }

    private static string Clean(string text)
    {
        return CardNumber().Replace(Email().Replace(text, "[email]"), "[card number]");
    }

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(\.[\w-]+)+")]
    private static partial Regex Email();

    // 13 to 19 digits, with optional spaces or hyphens between them.
    [GeneratedRegex(@"\b\d(?:[ -]?\d){12,18}\b")]
    private static partial Regex CardNumber();

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/remove-private-data", AskAsync);
    }

    private static async Task<RemovePrivateDataResponse> AskAsync(RemovePrivateDataRequest request, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(request.Message, cancellationToken: cancellationToken);

        return new RemovePrivateDataResponse(response.Text);
    }
}

public record RemovePrivateDataRequest(string Message);

public record RemovePrivateDataResponse(string Answer);
