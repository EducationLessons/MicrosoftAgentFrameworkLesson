using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAPdf
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-a-pdf", ReadAsync);
    }

    // İstek gövdesi, PDF dosyasının kendisidir.
    private async static Task<IResult> ReadAsync(string question, HttpRequest request, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Bir PDF dosyası gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Yalnızca media type farklıdır. PDF önce görsellere dönüştürülmez.
        DataContent pdf = await DataContent.LoadFromAsync(request.Body, "application/pdf", cancellationToken);

        ChatMessage[] messages =
        [
            new(ChatRole.System, "Yalnızca ekteki dosyaya göre cevap ver. Cevap dosyada yoksa bunu söyle."),
            new(ChatRole.User, [new TextContent(question), pdf])
        ];

        ChatResponse response = await chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);

        return Results.Ok(new ReadAPdfResponse(response.Text, response.Usage?.InputTokenCount));
    }
}

public record ReadAPdfResponse(string Answer, long? InputTokens);
