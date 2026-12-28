using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;

public static class PdfStructure
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/pdf-structure", ReadAsync);
    }

    private static async Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("pdf-structure")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Send a PDF file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload.pdf", "application/pdf", cancellationToken: cancellationToken);

        // Every element knows its role and the page it came from.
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
