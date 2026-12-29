// E-posta adreslerini ve kart numaralarını, mesaj modele gitmeden önce çıkaran bir middleware ekler.

using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_MiddlewarePipelines.Protection;

public static partial class RemovePrivateData
{
    private const string ClientKey = "remove-private-data";

    // Pipeline: kişisel verileri çıkar, ardından normal istemci (telemetri ve model).
    public static void AddClient(IServiceCollection services)
    {
        services.AddKeyedChatClient(ClientKey, provider => provider.GetRequiredService<IChatClient>())
            .UsePrivateDataRemoval();
    }

    public static ChatClientBuilder UsePrivateDataRemoval(this ChatClientBuilder builder)
    {
        return builder.Use((messages, options, next, cancellationToken) => next(messages.Select(Clean), options, cancellationToken));
    }

    // Değiştirilmiş bir kopya döndürür. Orijinal mesaj çağıranda kalır.
    private static ChatMessage Clean(ChatMessage message)
    {
        ChatMessage copy = message.Clone();
        copy.Contents = [.. message.Contents.Select(content => content is TextContent text ? new TextContent(Clean(text.Text)) : content)];
        return copy;
    }

    private static string Clean(string text)
    {
        return CardNumber().Replace(Email().Replace(text, "[email]"), "[kart numarası]");
    }

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(\.[\w-]+)+")]
    private static partial Regex Email();

    // 13 ile 19 arası rakam; aralarında isteğe bağlı boşluk ya da tire olabilir.
    [GeneratedRegex(@"\b\d(?:[ -]?\d){12,18}\b")]
    private static partial Regex CardNumber();

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/remove-private-data", AskAsync);
    }

    private async static Task<RemovePrivateDataResponse> AskAsync(RemovePrivateDataRequest request, [FromKeyedServices(ClientKey)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        ChatResponse response = await chatClient.GetResponseAsync(request.Message, cancellationToken: cancellationToken);

        return new RemovePrivateDataResponse(response.Text);
    }
}

public record RemovePrivateDataRequest(string Message);

public record RemovePrivateDataResponse(string Answer);
