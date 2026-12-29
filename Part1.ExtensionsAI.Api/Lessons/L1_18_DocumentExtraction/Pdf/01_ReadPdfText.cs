// Bir PDF'in içindeki metni model kullanmadan okur.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Pdf;

public static class ReadPdfText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-pdf-text", ReadAsync);
    }

    // İstek gövdesi, PDF dosyasının kendisidir.
    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("pdf-text")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Bir PDF dosyası gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // İkinci argüman yalnızca sonuç için bir addır. İstemcinin açtığı bir dosya yolu değildir.
        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload.pdf", "application/pdf", cancellationToken: cancellationToken);

        // EnumerateContent, iç içe olanlar dahil tüm bölümleri dolaşır.
        string text = string.Join("\n\n", document.EnumerateContent()
            .Select(element => element.Content)
            .OfType<TextContent>()
            .Select(content => content.Text));

        // Taranmış belge istemci için hata değildir. Hiç metin içermeyen bir belge döndürür.
        if (string.IsNullOrWhiteSpace(text))
        {
            return Results.Problem("Bu PDF metin içermiyor. Büyük olasılıkla taranmış bir belge.", statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return Results.Ok(new ReadPdfTextResponse(document.SourcePages.Count, text));
    }
}

public record ReadPdfTextResponse(int Pages, string Text);
