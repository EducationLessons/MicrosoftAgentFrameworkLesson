using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ImageDetail
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/image-detail", ReadWithDetailAsync);
    }

    private static async Task<IResult> ReadWithDetailAsync(
        string question, string detail, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PNG or JPEG image.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // "low" shrinks the image before the model sees it, so it costs fewer tokens. "high" keeps more detail.
        image.AdditionalProperties = new AdditionalPropertiesDictionary { ["detail"] = detail };

        ChatMessage message = new(ChatRole.User, [new TextContent(question), image]);
        ChatResponse response = await chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);

        return Results.Ok(new ImageDetailResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ImageDetailResponse(string Answer, long? InputTokens);
