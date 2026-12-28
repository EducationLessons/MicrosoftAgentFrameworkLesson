using Microsoft.Extensions.AI;
using Microsoft.Extensions.DocumentExtraction;
using Microsoft.Extensions.Documents;

namespace Part1.ExtensionsAI.Api.Lessons.L1_19_DocumentExtraction;

public static class ScanStructure
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/scan-structure", ReadAsync);
    }

    private async static Task<IResult> ReadAsync(
        HttpRequest request, [FromKeyedServices("scan-structure")] DocumentExtractionClient extractor, CancellationToken cancellationToken)
    {
        if (request.ContentType is not ("application/pdf" or "image/png" or "image/jpeg"))
        {
            return Results.Problem("Send a PDF, PNG or JPEG file.", statusCode: StatusCodes.Status415UnsupportedMediaType);
        }

        ExtractionDocument document;
        try
        {
            document = await extractor.ExtractAsync(request.Body, "upload", request.ContentType, cancellationToken: cancellationToken);
        }
        catch (InvalidDataException exception)
        {
            // The model answered, but its JSON breaks the rules, for example with two cells in the same place.
            return Results.Problem(exception.Message, statusCode: StatusCodes.Status502BadGateway);
        }

        // Text outside the tables is still Markdown, one element for each page.
        string text = string.Join("\n\n", document.EnumerateContent()
            .OfType<ExtractionDocumentTextElement>()
            .Select(element => ((TextContent)element.Content!).Text));

        // A table is a grid. A position is null when it is empty or covered by a merged cell.
        TableCell[][] tables =
        [
            .. document.EnumerateContent()
                .OfType<ExtractionDocumentTableElement>()
                .Select(table => table.Cells
                    .OfType<ExtractionDocumentTableCell>()
                    .Select(cell => new TableCell(cell.RowIndex, cell.ColumnIndex, cell.RowSpan, cell.ColumnSpan,
                        cell.Role, (cell.Content?.Content as TextContent)?.Text))
                    .ToArray())
        ];

        UsageDetails? usage = (document.RawRepresentation as ChatResponse)?.Usage;

        return Results.Ok(new ScanStructureResponse(text, tables, usage?.InputTokenCount, usage?.OutputTokenCount));
    }
}

public record ScanStructureResponse(string Text, TableCell[][] Tables, long? InputTokens, long? OutputTokens);

public record TableCell(int Row, int Column, int RowSpan, int ColumnSpan, string? Role, string? Text);
