// Bir PDF'i başlık ve metin bloklarına ayırır, her bloğun hangi sayfadan geldiğini gösterir.

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_18_DocumentExtraction.Pdf;

public static class PdfStructure
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/pdf-structure", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("pdf-structure")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Bir PDF dosyası gönderin.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload.pdf", "application/pdf", cancellationToken: cancellationToken);

        // Her öğe rolünü ve geldiği sayfayı bilir.
        PdfBlock[] blocks =
        [
            .. document.EnumerateContent()
                .OfType<ExtractionDocumentTextElement>()
                .Select(element => new PdfBlock(
                    element.Sources[0].Page.PageNumber,
                    element.Role ?? "text",
                    ((TextContent)element.Content!).Text))
        ];

        int tables = document.EnumerateContent().OfType<ExtractionDocumentTableElement>().Count();

        return Results.Ok(new PdfStructureResponse(tables, blocks));
    }
}

public record PdfStructureResponse(int Tables, PdfBlock[] Blocks);

public record PdfBlock(int? Page, string Role, string Text);
