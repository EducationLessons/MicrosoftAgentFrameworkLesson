using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ImageDetail
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/image-detail", ReadWithDetailAsync);
    }

    private async static Task<IResult> ReadWithDetailAsync(
        string question, string detail, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("PNG ya da JPEG biçiminde bir görsel gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // "low", model görmeden önce görseli küçültür, bu yüzden daha az token harcar. "high" daha fazla ayrıntıyı korur.
        image.AdditionalProperties = new AdditionalPropertiesDictionary { ["detail"] = detail };

        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);
        ChatResponse response = await chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new ImageDetailResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ImageDetailResponse(string Answer, long? InputTokens);
