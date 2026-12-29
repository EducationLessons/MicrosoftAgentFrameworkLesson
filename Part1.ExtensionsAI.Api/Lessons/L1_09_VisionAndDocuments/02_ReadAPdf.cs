// Yüklenen bir PDF'i soruyla birlikte modele gönderir ve belgeye göre cevap alır.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_09_VisionAndDocuments;

public static class ReadAPdf
{
    public static void Map(RouteGroupBuilder lesson)
    {
        // IFormFile alan endpoint'ler antiforgery token'ı ister. Burada cookie ile giriş yok, bu yüzden kapatılır.
        lesson.MapPost("/read-a-pdf", ReadAsync).DisableAntiforgery();
    }

    // PDF, multipart/form-data isteğindeki "file" alanından gelir.
    private async static Task<IResult> ReadAsync(string question, IFormFile file, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (file.ContentType is not "application/pdf")
        {
            return Results.Problem("Bir PDF dosyası gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Yalnızca media type farklıdır. PDF önce görsellere dönüştürülmez.
        await using Stream stream = file.OpenReadStream();
        DataContent pdf = await DataContent.LoadFromAsync(stream, "application/pdf", cancellationToken);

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
