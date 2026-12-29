// Modelin cevabını, yazıldıkça parça parça server-sent events ile gönderir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_05_StreamingResponses;

public static class StreamText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/stream-text", Ask);
    }

    private static IResult Ask(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // HTTP yanıtını açık tutar ve her parça için bir "text" olayı yazar.
        return Results.ServerSentEvents(StreamAnswer(question, chatClient, cancellationToken), eventType: "text");
    }

    private static IAsyncEnumerable<string> StreamAnswer(
        string question,
        IChatClient chatClient,
        CancellationToken cancellationToken)
    {
        // Select ve Where, model hâlâ yazarken her parça için bir kez çalışır.
        // Bazı güncellemeler metin taşımaz; örneğin sondaki token kullanımı.
        return chatClient.GetStreamingResponseAsync(question, cancellationToken: cancellationToken)
            .Select(update => update.Text)
            .Where(text => text.Length > 0);
    }
}
