// Yüklenen bir görseli soruyla birlikte modele gönderir ve görsele göre cevap alır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAnImage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // IFormFile alan endpoint'ler antiforgery token'ı ister. Burada cookie ile giriş yok, bu yüzden kapatılır.
        lesson.MapPost("/read-an-image", ReadAsync).DisableAntiforgery();
    }

    // Görsel, multipart/form-data isteğindeki "file" alanından gelir.
    private async static Task<IResult> ReadAsync(string question, IFormFile file, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (file.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // DataContent, byte'ları ve media type'ı tutar.
        await using Stream stream = file.OpenReadStream();
        DataContent image = await DataContent.LoadFromAsync(stream, file.ContentType, cancellationToken);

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
