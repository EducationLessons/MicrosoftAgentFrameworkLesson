// Görselin ayrıntı düzeyini ("low" ya da "high") seçerek cevabın ve token kullanımının nasıl değiştiğini gösterir.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ImageDetail
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // IFormFile alan endpoint'ler antiforgery token'ı ister. Burada cookie ile giriş yok, bu yüzden kapatılır.
        lesson.MapPost("/image-detail", ReadWithDetailAsync).DisableAntiforgery();
    }

    private async static Task<IResult> ReadWithDetailAsync(
        string question, string detail, IFormFile file, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (file.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        await using Stream stream = file.OpenReadStream();
        DataContent image = await DataContent.LoadFromAsync(stream, file.ContentType, cancellationToken);

        // "low", model görmeden önce görseli küçültür, bu yüzden daha az token harcar. "high" daha fazla ayrıntıyı korur.
        image.AdditionalProperties = new AdditionalPropertiesDictionary { ["detail"] = detail };

        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);
        ChatResponse response = await chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new ImageDetailResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ImageDetailResponse(string Answer, long? InputTokens);
