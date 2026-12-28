using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAnImage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-an-image", ReadAsync);
    }

    // İstek gövdesi, görsel dosyasının kendisidir.
    private async static Task<IResult> ReadAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // DataContent, byte'ları ve media type'ı tutar.
        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // Tek bir user mesajı hem soruyu hem görseli taşır.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Yalnızca ekteki dosyaya göre cevap ver. Cevap dosyada yoksa bunu söyle."),
            new(ChatRole.User, [new TextContent(question), image])
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return Results.Ok(new ReadAnImageResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ReadAnImageResponse(string Answer, long? InputTokens);
