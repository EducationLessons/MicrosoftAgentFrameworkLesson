using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAPdf
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-a-pdf", ReadAsync);
    }

    // The request body is the PDF file itself.
    private static async Task<IResult> ReadAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Send a PDF file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Only the media type is different. The PDF is not converted to images first.
        DataContent pdf = await DataContent.LoadFromAsync(request.Body, "application/pdf", cancellationToken);

        ChatMessage[] messages =
        [
            new(ChatRole.System, "Answer only from the attached file. If the answer is not in it, say so."),
            new(ChatRole.User, [new TextContent(question), pdf])
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return Results.Ok(new ReadAPdfResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ReadAPdfResponse(string Answer, long? InputTokens);
