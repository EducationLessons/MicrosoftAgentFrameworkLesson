// Taranmış bir belgeyi vision modeline okutur ve metnini Markdown olarak alır.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Scan;

public static class ReadAScan
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-a-scan", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("scan-text")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("application/pdf" or "image/png" or "image/jpeg"))
        {
            return Results.Problem("PDF, PNG ya da JPEG biçiminde bir dosya gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // Metin içeren PDF ile aynı çağrı. Yalnızca kayıtlı istemci farklıdır.
        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload", request.ContentType, cancellationToken: cancellationToken);

        // Modelin cevabının tamamı, Markdown içeren tek bir metin öğesidir.
        string markdown = string.Concat(document.EnumerateContent()
            .Select(element => element.Content)
            .OfType<TextContent>()
            .Select(content => content.Text));

        // Ham sonuç ChatResponse'tur, bu yüzden token kullanımına erişilebilir.
        UsageDetails? usage = (document.RawRepresentation as ChatResponse)?.Usage;

        return Results.Ok(new ReadAScanResponse(markdown, usage?.InputTokenCount, usage?.OutputTokenCount));
    }
}

public record ReadAScanResponse(string Markdown, long? InputTokens, long? OutputTokens);
