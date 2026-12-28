using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;

public static class ReadPdfText
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/read-pdf-text", ReadAsync);
    }

    // The request body is the PDF file itself.
    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("pdf-text")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not "application/pdf")
        {
            return Results.Problem("Send a PDF file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        // The second argument is only a name for the result. It is not a path that the client opens.
        ExtractionDocument document = await extractor.ExtractAsync(
            request.Body, "upload.pdf", "application/pdf", cancellationToken: cancellationToken);

        // EnumerateContent walks through all sections, also when sections are inside other sections.
        string text = string.Join("\n\n", document.EnumerateContent()
            .Select(element => element.Content)
            .OfType<TextContent>()
            .Select(content => content.Text));

        // A scan is not an error for the client. It returns a document without any text.
        if (string.IsNullOrWhiteSpace(text))
        {
            return Results.Problem("This PDF contains no text. It is probably a scan.", statusCode: StatusCodes.Status422UnprocessableEntity);
        }

        return Results.Ok(new ReadPdfTextResponse(document.SourcePages.Count, text));
    }
}

public record ReadPdfTextResponse(int Pages, string Text);
