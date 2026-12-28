using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAnImage
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-an-image", ReadAsync);
    }

    // The request body is the image file itself.
    private static async Task<IResult> ReadAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PNG or JPEG image.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // DataContent holds the bytes and their media type.
        DataContent image = await DataContent.LoadFromAsync(request.Body, request.ContentType, cancellationToken);

        // One user message carries both the question and the image.
        ChatMessage[] messages =
        [
            new(ChatRole.System, "Answer only from the attached file. If the answer is not in it, say so."),
            new(ChatRole.User, [new TextContent(question), image])
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return Results.Ok(new ReadAnImageResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ReadAnImageResponse(string Answer, long? InputTokens);
